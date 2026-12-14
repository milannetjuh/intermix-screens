# Reads (and later edits) the boot partition of the Grote iPhone's Raspberry Pi card,
# inserted into this PC with a card reader. Windows only sees the small FAT boot partition.
#
#   pi-card.ps1                 find the card, back up the boot partition, show the settings
#   pi-card.ps1 -Url <adres>    also set the FullPageOS start page (fullpageos.txt)
#
# Nothing is deleted. Every changed file first gets a copy next to it named *.bak-intermix,
# and the whole partition is copied to Documents\IntermixPiBackup\<date>.
param(
  [string]$Url = ''
)
$ErrorActionPreference = 'Stop'

function Show-Section($t) { Write-Host ''; Write-Host "===== $t =====" }

# Find the boot partition: a drive holding config.txt next to start*.elf or fullpageos.txt.
$drive = $null
foreach ($d in Get-PSDrive -PSProvider FileSystem) {
  $r = $d.Root
  if ((Test-Path (Join-Path $r 'config.txt')) -and
      ((Test-Path (Join-Path $r 'fullpageos.txt')) -or (Get-ChildItem $r -Filter 'start*.elf' -ErrorAction SilentlyContinue))) {
    $drive = $r; break
  }
}
if (-not $drive) {
  Write-Host 'Geen Pi-kaart gevonden. Zit de kaart in de lezer en staat er een schijf (bijv. "boot") in Verkenner?'
  Write-Host 'Vraagt Windows om de schijf te formatteren: klik op Annuleren. Dat is het Linux-deel, niet aankomen.'
  exit 1
}
Write-Host "Pi-kaart gevonden op $drive"

$stamp = Get-Date -Format 'yyyy-MM-dd_HHmmss'
$backup = Join-Path ([Environment]::GetFolderPath('MyDocuments')) "IntermixPiBackup\$stamp"
New-Item -ItemType Directory -Force $backup | Out-Null
Copy-Item -Path (Join-Path $drive '*') -Destination $backup -Recurse -Force
Write-Host "Backup van de opstartpartitie: $backup"

Show-Section 'bestanden'
Get-ChildItem $drive | Select-Object Name, Length, LastWriteTime | Format-Table -AutoSize | Out-String -Width 200 | Write-Host

foreach ($f in 'fullpageos.txt', 'config.txt', 'cmdline.txt') {
  $p = Join-Path $drive $f
  Show-Section $f
  if (Test-Path $p) {
    Get-Content $p | Where-Object { $_ -notmatch '^\s*#' -and $_.Trim() -ne '' } | ForEach-Object { Write-Host $_ }
  } else { Write-Host '(niet aanwezig)' }
}

# Wifi files: show only network names, never passwords.
Show-Section 'wifi-bestanden (alleen namen)'
Get-ChildItem $drive -Filter '*wpa*' -ErrorAction SilentlyContinue | ForEach-Object {
  Write-Host "$($_.Name):"
  Get-Content $_.FullName | Where-Object { $_ -match '^\s*(ssid|country)\s*=' } | ForEach-Object { Write-Host "  $($_.Trim())" }
}
foreach ($f in 'ssh', 'ssh.txt', 'userconf', 'userconf.txt', 'firstrun.sh') {
  if (Test-Path (Join-Path $drive $f)) { Write-Host "$f staat erop" }
}

if ($Url) {
  Show-Section 'startpagina zetten'
  $p = Join-Path $drive 'fullpageos.txt'
  if (Test-Path $p) {
    Copy-Item $p "$p.bak-intermix" -Force
    [IO.File]::WriteAllText($p, "$Url`n")
    Write-Host "fullpageos.txt staat nu op: $Url (oude versie: fullpageos.txt.bak-intermix)"
  } else {
    Write-Host 'Geen fullpageos.txt op de kaart; startpagina niet aangepast.'
  }
}

Show-Section 'klaar'
Write-Host 'Werp de kaart veilig uit (Verkenner, rechtsklik, Uitwerpen) voordat je hem eruit haalt.'
