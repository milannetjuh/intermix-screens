# Intermix Screens

Automatische content op de schermen bij Intermix. Eerste stap: de **Grote iPhone** (staand scherm met een Raspberry Pi die opstart in Chromium).

## Grote iPhone: de player

De pagina `iphone/` speelt de video('s) uit `iphone/playlist.json` schermvullend en eindeloos af.

- Lege playlist of video die niet laadt: er verschijnt een Intermix-animatie, en de player probeert het elke 30 seconden opnieuw.
- Elke 5 minuten kijkt de player of de playlist veranderd is. Een nieuwe video staat er dus vanzelf op.
- Valt het internet weg, dan speelt hij de laatst geladen video gewoon door (offline cache).
- Hapert de video, dan start hij hem zelf opnieuw. 's Nachts om 04:00 herlaadt de pagina.

### Een video toevoegen of vervangen

1. Zet de video in `iphone/media/`, als MP4 (H.264), staand 1080 × 1920. Houd hem onder de 100 MB (limiet van GitHub).
2. Geef hem een **nieuwe bestandsnaam** bij elke wijziging (bijvoorbeeld `animatie-2026-12.mp4`). De schermen bewaren video's in hun cache op naam.
3. Zet hem in `iphone/playlist.json`:

```json
{
  "fit": "cover",
  "items": [
    { "type": "video", "src": "media/animatie-2026-12.mp4" }
  ]
}
```

Meerdere items spelen na elkaar. Een afbeelding kan ook: `{ "type": "image", "src": "media/poster.jpg", "seconds": 10 }`.
`"fit": "contain"` toont het hele beeld met zwarte randen in plaats van bij te snijden.

### Opties in de URL

| Optie | Wat het doet |
| --- | --- |
| `?rotate=90` of `?rotate=270` | Draait het beeld, als de Pi het scherm nog liggend aanstuurt |
| `?debug` | Toont onderin een regel met wat de player doet |
| `?playlist=pad/naar.json` | Een andere playlist gebruiken (om te testen) |

## De Raspberry Pi instellen

Eenmalig, met toetsenbord of via SSH op de Pi.

1. Zoek het opstartcommando van Chromium. Meestal staat het in een van deze bestanden:
   - `~/.config/lxsession/LXDE-pi/autostart`
   - `/etc/xdg/lxsession/LXDE-pi/autostart`
   - `~/.config/wayfire.ini` (sectie `[autostart]`) of `~/.config/labwc/autostart` op nieuwere Raspberry Pi OS
   - een eigen `.service`- of `.sh`-bestand: zoek met `grep -r chromium ~/.config /etc/xdg 2>/dev/null`
2. Vervang de URL in dat commando door het adres van de player. Het commando ziet er dan ongeveer zo uit:

   ```
   chromium-browser --kiosk --noerrdialogs --disable-infobars --autoplay-policy=no-user-gesture-required --check-for-update-interval=31536000 https://ADRES/intermix-screens/iphone/
   ```

3. Staat het beeld liggend? Zet het scherm op staand in **Voorkeuren → Screen Configuration** (of `rotate` in de beeldinstellingen). Lukt dat niet, gebruik dan `?rotate=90` in de URL.
4. Herstart de Pi (`sudo reboot`) en controleer dat de video start.
5. Optioneel: scherm uit buiten kantoortijden met een geplande taak (`crontab -e`).
