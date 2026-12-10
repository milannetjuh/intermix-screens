# Looks for the stand's Raspberry Pi on the office network (the subnet of this PC's wired connection).
# Prints every device with a Raspberry Pi network card, and every device with SSH (port 22) open.
$ErrorActionPreference = 'SilentlyContinue'
$cfg = Get-NetIPConfiguration | Where-Object { $_.IPv4DefaultGateway } | Select-Object -First 1
$ip = $cfg.IPv4Address.IPAddress
$prefix = ($ip -split '\.')[0..2] -join '.'
"Dit netwerk: $prefix.0/24 (deze pc: $ip)"

foreach ($name in 'fullpageos.local', 'fullpageos', 'raspberrypi.local', 'raspberrypi') {
  try { foreach ($a in [System.Net.Dns]::GetHostAddresses($name)) { if ($a.AddressFamily -eq 'InterNetwork') { "Op naam gevonden: $name -> $a" } } } catch {}
}

# Every address once pingen, zodat ze in de buurtabel komen, en tegelijk poort 22 testen
$tasks = @{}
foreach ($n in 1..254) {
  $addr = "$prefix.$n"
  if ($addr -eq $ip) { continue }
  $c = New-Object System.Net.Sockets.TcpClient
  $tasks[$addr] = @($c, $c.ConnectAsync($addr, 22))
}
Start-Sleep -Milliseconds 2500
$ssh = @()
foreach ($k in $tasks.Keys) { $c, $t = $tasks[$k]; if ($t.IsCompleted -and $c.Connected) { $ssh += $k }; $c.Close() }

# Raspberry Pi network card prefixes
$ouis = 'B8-27-EB', 'DC-A6-32', 'E4-5F-01', 'D8-3A-DD', '2C-CF-67', '28-CD-C1', '88-A2-9E'
$neigh = Get-NetNeighbor -AddressFamily IPv4 -InterfaceIndex $cfg.InterfaceIndex | Where-Object { $_.LinkLayerAddress -and $_.State -ne 'Unreachable' }
$pis = $neigh | Where-Object { $mac = $_.LinkLayerAddress; $ouis | Where-Object { $mac.StartsWith($_) } }
foreach ($p in $pis) { "RASPBERRY PI: $($p.IPAddress) ($($p.LinkLayerAddress))" + $(if ($ssh -contains $p.IPAddress) { ' SSH open' } else { '' }) }
"SSH open op: " + (($ssh | Sort-Object { [version]$_ }) -join ', ')
"Apparaten gezien: " + @($neigh).Count
