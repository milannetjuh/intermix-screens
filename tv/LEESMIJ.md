# IntermixTV: de presentatie op de tv's

Speelt de TV-presentatie van marketing af op de pc achter elke tv, als een soort screensaver.

- Na **5 minuten** zonder muis of toetsenbord start de presentatie op het volledige scherm, in een eindeloze lus.
- Zodra iemand de muis of het toetsenbord aanraakt (bijv. voor een meeting), sluit de presentatie meteen.
- Start niet als er een programma op volledig scherm staat, zoals een PowerPoint-diavoorstelling, een video of een gedeeld scherm.
- Nieuwe inhoud verschijnt binnen ongeveer een minuut, ook terwijl de presentatie loopt.
- Valt het netwerk weg, dan speelt de laatst gekopieerde versie gewoon door.

## Voor marketing

1. Open de presentatie in de afgesproken map (nu als test: `Claude werk\TV-presentatie (test)`).
2. Pas hem aan en sla op. Klaar.

Tips:
- Stel per dia een eigen tijd in via **Overgangen → Na**. Zonder tijd blijft een dia 8 seconden staan.
- Je mag ook losse afbeeldingen (`.jpg`, `.png`) of video's (`.mp4`) in de map zetten. Alles wordt op alfabetische volgorde afgespeeld.
- Sluit PowerPoint na het opslaan: zolang de presentatie open staat, wordt hij niet omgezet.

## Hoe het werkt

- `Converteren=ja` (alleen op één pc met PowerPoint): zet elke `.pptx` in de bronmap automatisch om naar een `.mp4` ernaast. De tv-pc's hebben daardoor zelf geen PowerPoint nodig.
- Elke tv-pc kopieert de `.mp4`, `.jpg` en `.png` uit de bronmap naar een eigen lokale map en speelt die af in Microsoft Edge (kioskmodus).
- Alles staat in `IntermixTV.ini`. Wijzigingen worden binnen een minuut opgepikt, opnieuw starten hoeft niet.
- Wat er gebeurt staat in `log.txt` naast het programma.

## Bouwen

```
bouw.cmd
```

Gebruikt de C#-compiler die standaard in Windows zit en maakt `IntermixTV.exe`.

## Installeren op een tv-pc

1. Kopieer deze map (met `IntermixTV.exe`) naar de pc.
2. Zet in `IntermixTV.ini`:
   - `Bron=` de netwerkmap, bijv. `\\nas\marketing\TV`
   - `Converteren=nee` (tenzij dit de pc is die de PowerPoint omzet)
3. Dubbelklik `installeer.cmd`. Het programma komt in `%USERPROFILE%\IntermixTV` en start voortaan automatisch na het inloggen. Beheerdersrechten zijn niet nodig.

Weghalen: `verwijder.cmd`.

## Voorwaarden op de tv-pc

- De pc logt automatisch in en gaat tijdens kantooruren niet in slaapstand.
- Geen automatische schermvergrendeling, anders staat het vergrendelscherm voor de presentatie.
- De tv start op de pc-ingang en heeft een aan- en uit-timer (instellingen op de tv zelf).

## Testen

- `IntermixTV.exe /nu` start de presentatie meteen (raak de muis aan om te stoppen).
- `IntermixTV.exe /sync` zet om en kopieert één keer, zonder af te spelen.
