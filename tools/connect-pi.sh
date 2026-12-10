#!/usr/bin/env bash
# Run in Git Bash on this PC while the stand is cabled DIRECTLY to this PC's network port,
# or pass the Pi's address (connect-pi.sh 192.168.5.x) when the stand is on the office network.
# This PC has no internet during that time; that is expected.
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"
ROOT="$(dirname "$HERE")"
LOG="$ROOT/pi-diagnose.txt"
URL="https://milannetjuh.github.io/intermix-screens/iphone/"

echo
echo "=== Grote iPhone koppelen ==="
echo
echo "Eerst de kantoor-wifi, zodat de Pi straks zelf online komt."
echo "Laat de naam leeg en druk op Enter om wifi over te slaan."
read -r -p "Wifi-naam: " SSID
WPASS=""
if [ -n "$SSID" ]; then
  read -r -s -p "Wifi-wachtwoord (je ziet niets tijdens het typen): " WPASS; echo
fi
echo
FOUND="${1:-}"
if [ -n "$FOUND" ]; then
  echo "De Pi zit op het kantoornetwerk: $FOUND"
else
echo "Nu de kabel:"
echo "  1. Haal de netwerkkabel van de kantoor-aansluiting uit deze pc."
echo "  2. Steek de kabel van de standaard (poort LAN) in deze pc."
echo "  3. Zet de standaard uit en weer aan."
read -r -p "Druk op Enter als dat gedaan is... " _

echo
echo "Zoeken naar de Pi (maximaal 5 minuten)..."
FOUND=""
# Als geheel doorgeven: regel voor regel via stdin stopt PowerShell stil bij de eerste functie
FINDPI="$(tr -d '\r' < "$HERE/find-pi.ps1" | iconv -f utf-8 -t utf-16le | base64 -w0)"
for i in $(seq 1 30); do
  RES="$(powershell.exe -NoProfile -NonInteractive -EncodedCommand "$FINDPI" 2>/dev/null | tr -d '\r' | grep -v '^$' | tail -1)"
  case "$RES" in
    NOLINK*) echo "  [$i] Nog geen kabelverbinding op deze pc...";;
    OFFICE*) echo "  [$i] Deze pc zit nog op het kantoornetwerk (${RES#OFFICE }). Wissel de kabel om.";;
    NONE*)   echo "  [$i] Nog niet gevonden. Gezien: ${RES#NONE }";;
    "")      echo "  [$i] ...";;
    *)       FOUND="$RES"; break;;
  esac
  sleep 10
done

fi

if [ -z "$FOUND" ]; then
  echo
  echo "Geen Pi met SSH gevonden. Steek de kantoorkabel terug en zeg het tegen Claude."
  { echo "Niet gevonden op $(date)."; echo "Laatste zoekresultaat: $RES"; } > "$LOG"
  read -r -p "Druk op Enter om af te sluiten... " _
  exit 1
fi

echo
echo "Gevonden: $FOUND"
echo "Je wordt zo om een wachtwoord gevraagd. Probeer:  raspberry"
echo "(Je ziet niets tijdens het typen. Vraagt hij het twee keer, typ het nog een keer.)"
echo

b64() { printf '%s' "$1" | base64 -w0; }
SCRIPT="$(tr -d '\r' < "$HERE/pi-remote.sh" \
  | sed -e "s|__URL__|$URL|" -e "s|__SSID_B64__|$(b64 "$SSID")|" -e "s|__PASS_B64__|$(b64 "$WPASS")|" \
  | base64 -w0)"

ssh -t -o StrictHostKeyChecking=accept-new -o UserKnownHostsFile=/dev/null -o ConnectTimeout=15 \
  "pi@$FOUND" "echo $SCRIPT | base64 -d > /tmp/intermix-fix.sh && sudo bash /tmp/intermix-fix.sh; rm -f /tmp/intermix-fix.sh" \
  2>&1 | tee "$LOG"

echo
echo "Klaar. Het verslag staat in: $LOG"
if [ -n "${1:-}" ]; then echo "Zeg het tegen Claude."; else echo "Steek nu de kantoorkabel terug in deze pc en zeg het tegen Claude."; fi
read -r -p "Druk op Enter om af te sluiten... " _
