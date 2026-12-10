# Prints the address of the first device on the direct Ethernet link that has SSH open.
# Passed to "powershell -EncodedCommand" by connect-pi.sh, so the execution policy does not apply.
$ErrorActionPreference = 'SilentlyContinue'
$ProgressPreference = 'SilentlyContinue'
$adapter = Get-NetAdapter -Physical | Where-Object { $_.MediaType -eq '802.3' -and $_.Status -eq 'Up' } | Select-Object -First 1
if (-not $adapter) { Write-Output 'NOLINK'; return }
$if = $adapter.ifIndex
# Still on the office network (a normal DHCP address)? Then do not search: we only talk to the direct cable.
$v4 = Get-NetIPAddress -InterfaceIndex $if -AddressFamily IPv4 | Where-Object { $_.IPAddress -notlike '169.254.*' }
$gw = (Get-NetIPConfiguration -InterfaceIndex $if).IPv4DefaultGateway.NextHop
if ($v4 -and $gw -and (Test-Connection -ComputerName $gw -Count 1 -Quiet)) { Write-Output ('OFFICE ' + $v4[0].IPAddress); return }

function Test-Ssh([string]$addr) {
  $c = New-Object System.Net.Sockets.TcpClient
  try {
    $ip = [System.Net.IPAddress]::Parse($addr.Split('%')[0])
    if ($ip.AddressFamily -eq 'InterNetworkV6') { $ip.ScopeId = $if }
    $t = $c.ConnectAsync($ip, 22)
    return ($t.Wait(1500) -and $c.Connected)
  } catch { return $false } finally { $c.Close() }
}

$candidates = New-Object System.Collections.Generic.List[string]

# 1. By name (mDNS): FullPageOS and plain Raspberry Pi OS defaults.
foreach ($name in 'fullpageos.local', 'raspberrypi.local') {
  try {
    foreach ($a in [System.Net.Dns]::GetHostAddresses($name)) {
      if ($a.AddressFamily -eq 'InterNetwork' -and $a.IPAddressToString -like '169.254.*') { $candidates.Add($a.IPAddressToString) }
      elseif ($a.IsIPv6LinkLocal) { $candidates.Add(($a.IPAddressToString.Split('%')[0]) + "%$if") }
    }
  } catch {}
}

# 2. Neighbours on the cable: wake them with an all-nodes IPv6 ping, then read the neighbour table.
ping -n 2 -w 500 "ff02::1%$if" | Out-Null
Get-NetNeighbor -InterfaceIndex $if |
  Where-Object { $_.State -ne 'Unreachable' -and $_.State -ne 'Permanent' -and
                 $_.LinkLayerAddress -and $_.LinkLayerAddress -notmatch '^(00-00-00-00-00-00|33-33|01-00-5E|FF-FF-FF)' } |
  ForEach-Object {
    if ($_.AddressFamily -eq 'IPv6') { $candidates.Add($_.IPAddress.Split('%')[0] + "%$if") }
    elseif ($_.IPAddress -like '169.254.*') { $candidates.Add($_.IPAddress) }
  }

foreach ($c in ($candidates | Select-Object -Unique)) {
  if (Test-Ssh $c) { Write-Output $c; return }
}
Write-Output ('NONE ' + (($candidates | Select-Object -Unique) -join ' '))
