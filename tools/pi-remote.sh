#!/bin/bash
# Runs ON the Raspberry Pi (as root, via sudo). Sent by connect-pi.sh.
# 1. Writes a diagnostic report (no passwords) to stdout.
# 2. Adds the office wifi.
# 3. Sets the FullPageOS start page to the Intermix player.
# 4. Reboots.
URL="__URL__"
SSID="$(echo '__SSID_B64__' | base64 -d)"
WPASS="$(echo '__PASS_B64__' | base64 -d)"

section() { echo; echo "===== $1 ====="; }

BOOT=/boot
[ -f /boot/firmware/config.txt ] && BOOT=/boot/firmware

section "systeem"
tr -d '\0' < /proc/device-tree/model 2>/dev/null; echo
hostname
head -4 /etc/os-release
uname -a
uptime

section "voeding en temperatuur"
vcgencmd get_throttled 2>/dev/null
vcgencmd measure_temp 2>/dev/null

section "beeld"
tvservice -s 2>/dev/null
for f in /sys/class/drm/*/status; do [ -f "$f" ] && echo "$f: $(cat "$f")"; done
for f in /sys/class/drm/*/modes; do [ -s "$f" ] && { echo "$f:"; head -5 "$f"; }; done
for f in /sys/class/drm/*/enabled; do [ -f "$f" ] && echo "$f: $(cat "$f")"; done

section "config.txt"
grep -v '^[[:space:]]*#' "$BOOT/config.txt" | grep -v '^[[:space:]]*$'

section "cmdline.txt"
cat "$BOOT/cmdline.txt"

section "boot-map"
ls "$BOOT"

section "fullpageos.txt"
cat "$BOOT/fullpageos.txt" 2>/dev/null

section "kiosk-start"
for f in $(grep -rIl -i -E 'chromium|kiosk' /home/pi/scripts /home/pi/.config/autostart /home/pi/.config/lxsession /etc/xdg/lxsession /etc/xdg/autostart 2>/dev/null | head -6); do
  echo "--- $f"; head -60 "$f"
done

section "processen"
ps -eo pid,etime,cmd | grep -i -E 'chrom|xorg|lightdm|x11vnc|wpa_supp|dhcpcd|NetworkManager' | grep -v grep | cut -c1-220

section "fouten deze opstart"
journalctl -b -p err --no-pager 2>/dev/null | tail -40

section "kernel beeld"
dmesg 2>/dev/null | grep -i -E 'hdmi|vc4|drm|edid|fb0' | tail -30

section "xorg"
grep -h -E '\(EE\)|\(WW\)' /var/log/Xorg.0.log /home/pi/.local/share/xorg/Xorg.0.log 2>/dev/null | tail -25

section "netwerk voor"
ip -br addr
grep -h -E '^\s*(ssid|country)' /etc/wpa_supplicant/wpa_supplicant.conf "$BOOT"/*wpa* 2>/dev/null

# ---------- wifi ----------
section "wifi instellen"
if [ -z "$SSID" ]; then
  echo "Geen wifi-naam opgegeven, overgeslagen."
elif systemctl is-active --quiet NetworkManager; then
  echo "NetworkManager gevonden."
  nmcli radio wifi on
  nmcli dev wifi rescan 2>/dev/null; sleep 5
  nmcli dev wifi connect "$SSID" password "$WPASS" 2>&1 | sed 's/password.*/password ***/'
else
  if [ ${#WPASS} -lt 8 ] || [ ${#WPASS} -gt 63 ]; then
    echo "Wachtwoord moet 8 tot 63 tekens zijn; wifi overgeslagen."
  else
    BLOCK="$(wpa_passphrase "$SSID" "$WPASS" | sed '/#psk=/d' | sed 's/^}$/\tpriority=10\n}/')"
    TARGETS="/etc/wpa_supplicant/wpa_supplicant.conf"
    for f in "$BOOT"/fullpageos-wpa-supplicant.txt "$BOOT"/octopi-wpa-supplicant.txt; do [ -f "$f" ] && TARGETS="$TARGETS $f"; done
    for f in $TARGETS; do
      [ -f "$f" ] && cp "$f" "$f.bak-intermix"
      if [ ! -s "$f" ] || ! grep -q '^ctrl_interface' "$f"; then
        printf 'ctrl_interface=DIR=/var/run/wpa_supplicant GROUP=netdev\nupdate_config=1\ncountry=NL\n\n' | cat - "$f" 2>/dev/null > "$f.new" && mv "$f.new" "$f"
      fi
      grep -q '^country=' "$f" || sed -i '1i country=NL' "$f"
      printf '\n%s\n' "$BLOCK" >> "$f"
      echo "Toegevoegd aan $f (backup: $f.bak-intermix)"
    done
    rfkill unblock wifi 2>/dev/null
    wpa_cli -i wlan0 reconfigure 2>&1
  fi
fi
echo "Wachten op verbinding (20 s)..."
sleep 20
section "netwerk na"
ip -br addr
iwgetid 2>/dev/null

# ---------- start page ----------
section "startpagina"
if [ -f "$BOOT/fullpageos.txt" ]; then
  cp "$BOOT/fullpageos.txt" "$BOOT/fullpageos.txt.bak-intermix"
  echo "$URL" > "$BOOT/fullpageos.txt"
  echo "fullpageos.txt gezet op $URL (backup: fullpageos.txt.bak-intermix)"
else
  echo "Geen fullpageos.txt gevonden; startpagina niet aangepast."
fi

section "klaar"
echo "De Pi herstart over 3 seconden."
sync
setsid sh -c 'sleep 3; reboot' >/dev/null 2>&1 < /dev/null &
