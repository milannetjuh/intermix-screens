# IntermixTV: de presentatie op de tv's

Speelt de TV-presentatie van marketing af op de pc achter elke tv, als een soort screensaver.

- Na **5 minuten** zonder muis of toetsenbord start de presentatie op het volledige scherm, in een eindeloze lus.
- Zodra iemand de muis of het toetsenbord aanraakt (bijv. voor een meeting), sluit de presentatie meteen.
- Start niet als er een programma op volledig scherm staat, zoals een PowerPoint-diavoorstelling, een video of een gedeeld scherm.
- Nieuwe inhoud verschijnt binnen ongeveer een minuut, ook terwijl de presentatie loopt.
- Valt het netwerk weg, dan speelt de laatst gekopieerde versie gewoon door.

## Het icoon naast de klok

IntermixTV staat als Intermix-icoon in het systeemvak, rechtsonder naast de klok (eventueel achter het pijltje ^).

- **Klik** op het icoon voor het instellingenvenster:
  - **Nu afspelen**: start de presentatie meteen.
  - **Pauzeren**: 30 minuten, 1 uur, 2 uur of de rest van de dag geen presentatie (bijv. tijdens een lange meeting). **Hervatten** heft de pauze op.
  - **Wat wordt er afgespeeld**: alle dia's, of één gekozen bestand uit de map. **Dia's bewerken** opent de editor (zie hieronder).
  - **Welkom heten**: typ de naam van de bezoeker of het bedrijf en klik **Tonen**. Tussen de presentatie door verschijnt dan een welkomstscherm in de huisstijl ("Welkom, …! Fijn dat je er bent!"). De naam wordt aan het eind van de dag vanzelf gewist.
  - **Wachttijd**: na hoeveel minuten zonder gebruik de presentatie start.
- **Rechtsklik** op het icoon voor een snelmenu met dezelfde acties en **Afsluiten**.
- Het programma nog een keer starten opent gewoon het venster van de versie die al draait.

## Voor marketing

### Dia's maken in de editor

Klik op het Intermix-icoon naast de klok en kies **Dia's bewerken**. Er opent een venster met links de dia's, in het midden een voorbeeld en rechts de velden.

Soorten dia's, allemaal in de huisstijl en met vloeiende animaties:

- **Nieuws**: kopje, titel, korte tekst, eventueel een foto en een QR-code.
- **Evenement**: naam, datum, tijd, plaats, tekst, een foto of video en een QR-code (bijvoorbeeld om je aan te melden). Toont "Vandaag", "Morgen" of "Over 5 dagen" en verdwijnt vanzelf na de dag zelf.
- **Verjaardag**: naam en verjaardag. Komt alleen op de dag zelf in beeld, standaard elk jaar. Zet alle verjaardagen in één map, dan regelt het zich vanzelf.
- **Welkom**: voor bezoek, met het logo van de bezoeker en een achtergrondfoto. Zet bij *Tonen vanaf* en *tot en met* de dag van het bezoek.
- **Vacature**: functie, tot vijf punten en een QR-code naar de vacature.
- **Cijfers**: drie getallen die in beeld optellen, zoals 1.250 of 98%.
- **Agenda**: vult zichzelf met de eerstvolgende vier evenementen. Niets gepland? Dan slaat de tv hem over.
- **Tekst**: één korte boodschap op petrol, blauw, oranje of wit, met eventueel een QR-code.
- **Referentie**: quote van een klant met naam, functie, bedrijf en eventueel een foto of logo.
- **Weer**: het actuele weer in Sliedrecht en de komende drie dagen.
- **Afbeelding of video**: een bestand uit de map, bijvoorbeeld een PowerPoint die al naar video is omgezet.

**Mappen.** Met **Nieuwe map** maak je groepen, zoals Evenementen, Verjaardagen, Concepten of Over Pimmix. De tv speelt de mappen van boven naar beneden. Klik op een map om hem een naam te geven, uit te zetten (alle dia's erin gaan dan in één keer van de tv) of alleen op bepaalde tv's te tonen. Met de pijltjes verschuif je dia's; bovenaan of onderaan een map schuift een dia naar de map ernaast.

**Tonen op.** Per dia en per map kies je *Alle tv's* of alleen bepaalde tv's. Een tv verschijnt in die lijst na zijn eerste start.

**Wanneer.** Per dia stel je in hoe lang hij in beeld blijft, vanaf en tot welke datum en tijd hij getoond wordt, en of hij aan staat. Leeg laten betekent altijd. De tv bekijkt dit elke ronde opnieuw, dus een dia "vanaf 14.00 uur" verschijnt ook echt om 14.00 uur.

Met **Uploaden** zet je een foto, logo of video direct in de map. Klik **Opslaan** (of Ctrl+S); binnen een minuut staat het op de tv's. Onder in beeld staan altijd het logo, de temperatuur en de tijd.

De vorige versie wordt bij elk opslaan bewaard als `~dias-vorige.json` in de map.

### Andere dia's per tv

Elke tv maakt bij de eerste start zelf een map aan: `Per tv\<pc-naam>` in de map met presentaties (bijvoorbeeld `Per tv\IM-JACHTZAAL`).

- Staat er niets in die map, dan speelt de tv de gedeelde dia's (de map zelf).
- Staan er dia's, foto's of video's in, dan speelt de tv alleen die.
- In de editor kies je bovenaan **Dia's voor**: *Alle tv's* of één tv. Opslaan gaat dan naar die map.
- Haal je alle dia's van een tv weg en sla je op, dan speelt die tv weer de gedeelde dia's.

### Twee mappen gelijk houden

Met `SpiegelNaar=` in IntermixTV.ini kopieert die pc elke minuut alle dia's en bestanden (ook `Per tv`) uit de Bron-map naar een tweede map. Dat werkt in één richting: bewerk alleen de Bron-map, want wijzigingen in de spiegelmap worden overschreven. Zet dit op één pc, bijvoorbeeld die van marketing; tv-pc's krijgen het nooit mee.

Met `PubliceerNaar=` publiceert `publiceer.cmd` het programma naar meerdere mappen tegelijk (gescheiden door `|`).

### PowerPoint

Je kunt nog steeds een PowerPoint in de map zetten. Die wordt vanzelf een video; voeg hem in de editor toe als **Afbeelding of video**.

- Stel per dia een eigen tijd in via **Overgangen → Na**. Zonder tijd blijft een dia 8 seconden staan.
- Sluit PowerPoint na het opslaan: zolang de presentatie open staat, wordt hij niet omgezet.

Zolang er nog geen dia's zijn gemaakt, speelt de tv alle video's en afbeeldingen uit de map op alfabetische volgorde.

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

1. Log op de tv-pc in met het account dat er altijd op ingelogd blijft.
2. Open `\\intermix-nas\Marketing\001-Intermix\Content Flow\Intermix TV\IntermixTV-programma` in de Verkenner.
3. Dubbelklik `installeer.cmd`. Het programma komt in `%USERPROFILE%\IntermixTV`, start voortaan automatisch na het inloggen en speelt de dia's uit de NAS-map. Beheerdersrechten zijn niet nodig.

De instellingen in die map zijn al goed voor een tv-pc (NAS als bron, PowerPoint niet omzetten, 5 minuten wachttijd). `publiceer.cmd` zet ze daar neer.

Weghalen: `verwijder.cmd`.

## Spelen zonder dat iemand zich aanmeldt

Windows laat op het aanmeldscherm geen programma's zien. Daarom meldt de tv-pc zich bij het opstarten zelf aan bij zijn eigen account; daarna start Intermix TV vanzelf en speelt na de wachttijd.

1. Meld je aan op de tv-pc met het account waarin Intermix TV is geinstalleerd.
2. Dubbelklik in de programmamap op de NAS op `automatisch-aanmelden.cmd` en klik op **Ja** bij de vraag om beheerdersrechten.
3. Volg de stappen: vinkje weg, twee keer het wachtwoord van dat account.

Let op: iedereen die bij de pc kan, kan dan in dat account. Gebruik op tv-pc's een eigen account zonder toegang tot gevoelige bestanden. Op pc's in een domein kan IT dit met een beleid blokkeren.

## Een nieuwe versie uitrollen

Je hoeft niet langs elke tv-pc. Na een aanpassing:

```
publiceer.cmd
```

Dit bouwt het programma en zet het in de map `IntermixTV-programma` in de bronmap (de NAS-map). Elke tv-pc kijkt elke 10 minuten of daar iets nieuws staat en neemt het over, ook als de presentatie speelt: die stopt dan heel even en gaat met de nieuwe versie meteen verder. (Tv's met een versie van vóór 10 december 2026 doen dat pas als er niets speelt.) Laat die map dus staan.

- Alleen het programma, de speler, de editor, de logo's en de lettertypes worden overgenomen. De instellingen (`IntermixTV.ini`) blijven per pc.
- Een kapot of half gekopieerd programma wordt geweigerd. Start de nieuwe versie niet goed, dan zet de pc binnen een halve minuut de vorige versie terug en slaat hij deze update voortaan over. Het logboek zegt wat er gebeurd is.
- Andere map gebruiken: `publiceer.cmd "\\nas\map"` en op de tv-pc's `UpdateMap=` in de ini. Bijwerken uitzetten op één pc: `Bijwerken=nee`.
- Vanuit de ontwikkelmap (waar de `.cs`-bestanden staan) werkt het programma zichzelf nooit bij.

## Logboeken

Elke pc zet elke minuut een kopie van zijn logboek op de NAS: `IntermixTV-programma\logboeken\<pc-naam>.txt`. Daar zie je zonder langs de tv te lopen wat er gebeurd is.

## Voorwaarden op de tv-pc

- De pc logt automatisch in en gaat tijdens kantooruren niet in slaapstand.
- Geen automatische schermvergrendeling, anders staat het vergrendelscherm voor de presentatie.
- De tv start op de pc-ingang en heeft een aan- en uit-timer (instellingen op de tv zelf).

## Testen

- `IntermixTV.exe /nu` start de presentatie meteen (raak de muis aan om te stoppen).
- `IntermixTV.exe /instellingen` start met het instellingenvenster open.
- `IntermixTV.exe /editor` opent de dia-editor.
- `IntermixTV.exe /sync` zet om en kopieert één keer, zonder af te spelen.
