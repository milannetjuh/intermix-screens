# IntermixTV: de presentatie op de tv's

Speelt de TV-presentatie van marketing af op de pc achter elke tv, als een soort screensaver.

- Na **5 minuten** zonder muis of toetsenbord start de presentatie op het volledige scherm, in een eindeloze lus.
- Zodra iemand de muis of het toetsenbord aanraakt (bijv. voor een meeting), sluit de presentatie meteen en vergrendelt de pc: je komt op het Windows-aanmeldscherm en typt je wachtwoord. Uit te zetten per tv met **Wachtwoord bij stoppen**.
- Start niet als er een programma op volledig scherm staat, zoals een PowerPoint-diavoorstelling, een video of een gedeeld scherm.
- Nieuwe inhoud verschijnt binnen ongeveer een minuut, ook terwijl de presentatie loopt.
- Valt het netwerk weg, dan speelt de laatst gekopieerde versie gewoon door.

## Het icoon naast de klok

IntermixTV staat als Intermix-icoon in het systeemvak, rechtsonder naast de klok (eventueel achter het pijltje ^).

- **Klik** op het icoon voor de instellingen. Alles staat op één pagina en wordt meteen bewaard:
  - **Nu op deze tv**: een kleine tv met de diavoorstelling van deze tv, wat hij nu doet en de knop **Nu afspelen** of **Stoppen**. Daaronder even pauzeren (30 minuten, 1 uur, 2 uur of de rest van de dag).
  - **Bezoeker welkom heten**: typ een naam en je ziet meteen het welkomstscherm. Het komt als eerste dia in beeld en verdwijnt aan het eind van de dag vanzelf.
  - **Presenteren**: de presentaties die je in de editor hebt gemaakt en de PowerPoints. Klik **Presenteren**; op de tv blader je met de pijltjes, Page Up/Page Down of een presenter (klikker). **Esc** stopt.
  - **Wat speelt deze tv**: alle dia's, alleen bepaalde mappen, één PowerPoint of één video of afbeelding.
  - Daaronder: na hoeveel minuten de tv start, de **schermtijden** (standaard werkdagen 07:30 tot 18:00) of **Scherm altijd aan**, live nieuws, geluid, niet starten bij volledig scherm, Windows-meldingen verbergen, wachtwoord bij stoppen, automatisch bijwerken en (onder **Hoe lang dia's in beeld blijven**) de tijden.
  - Onderaan de versie, waar de dia's vandaan komen en knoppen voor **Webpagina's voorbereiden**, de map en het logboek.
  Zonder Edge opent het oude instellingenvenster.
- **Rechtsklik** op het icoon voor een snelmenu met dezelfde acties, **Stoppen** en **Afsluiten**.
- **Bladeren tijdens de presentatie.** Met de pijltjes, Page Up/Page Down of een presenter ga je naar de vorige of volgende dia zonder dat de presentatie stopt. Daarna wacht de tv 2 minuten voor hij vanzelf verdergaat. Andere toetsen en de muis stoppen de presentatie zoals altijd.
- Het programma nog een keer starten opent gewoon het venster van de versie die al draait.

## Voor marketing

### Dia's maken in de editor

Klik op het Intermix-icoon naast de klok en kies **Dia's bewerken**. Er opent een venster met:

- links de **afspeellijst**: per map de dia's met een plaatje en in gewone woorden wat ze doen (*Nu te zien*, *Gepland vanaf 15 dec*, *Uit*). Slepen verandert de volgorde, ook naar een andere map;
- onderaan de knop **Nieuwe dia**, die alle soorten laat zien in drie groepen: *Zelf invullen*, *Vult zichzelf* en *Foto's en presentaties*;
- in het midden het **voorbeeld**, dat meteen verandert terwijl je typt, met pijltjes om door de dia's te bladeren;
- rechts drie tabbladen: **Inhoud** (de tekst en bestanden), **Stijl** (merk en uitvoering) en **Wanneer en waar** (periode, tv's, map, aan of uit).

Bovenaan zet **Op de tv zetten** (of Ctrl+S) alles binnen een minuut op de tv's. Ernaast staat of er nog wijzigingen zijn die nog niet op de tv staan.

- **Ongedaan maken** (of Ctrl+Z buiten een tekstveld) draait je laatste wijzigingen terug, stap voor stap, zolang de editor open is.
- **Geschiedenis** toont elke keer dat iemand op de tv zette, met wie en wanneer (de laatste 200 keer). **Terugzetten** zet een oude versie klaar in de editor; klik daarna zelf **Op de tv zetten**. De versies staan in de verborgen map `~geschiedenis` in de bronmap.
- **Met meerdere mensen tegelijk.** Zet iemand anders dia's op de tv terwijl jij de editor open hebt, dan laadt de editor de nieuwe versie vanzelf (als jij niets veranderd had) of meldt bovenaan dat iemand anders ook net opsloeg. Klik je dan **Op de tv zetten**, dan vraagt de editor eerst of je hun versie wilt laden of de jouwe op de tv wilt zetten. Er gaat dus nooit stilletjes werk verloren.

### De editor op een pc van marketing

Op pc's waar alleen dia's gemaakt worden: dubbelklik op de NAS op **Intermix TV installeren** en kies **2** (of dubbelklik `installeer-editor.cmd` in `IntermixTV-programma`). Dat zet het icoon naast de klok en **Intermix TV dia's bewerken** op het bureaublad en in het Startmenu. Er speelt geen diavoorstelling en de pc vergrendelt niet (`Rol=editor` in de ini). Updates komen net als op de tv's vanzelf binnen.

**Oude editor.** De vorige editor, met alle ontwerp-, sjabloon- en sneltoetsfuncties maar in de oude vormgeving, staat bovenaan rechts onder **Oude editor** (`editor-oud.html`). Hij werkt met dezelfde dia's; via **Nieuwe editor** ga je terug. In git is die versie gemarkeerd als `editor-v2`; de allereerste editor staat onder `editor-v1`.

### Kleuren per merk

Onder **Stijl** kies je per dia het merk: **Intermix**, **Pimmix**, **EZ-Mix** of **IJzersterk** (EZ-Pim heet nu Pimmix), met de kleuren, letters en het logo uit het huisstijlhandboek. Daaronder de uitvoering:

- *Zoals het sjabloon*: elke soort dia houdt zijn eigen ondergrond (nieuws donker, vacature licht, verjaardag in de merkkleur), in de kleuren van het merk;
- *Donker*, *Licht* of *Kleur*: de hele dia op die ondergrond.

Klik op een map om één stijl voor de hele map te kiezen, of gebruik bij een dia **Deze stijl voor de hele map**. Een dia zonder eigen keuze volgt zijn map. Bij foto's, video's en PowerPoints verandert alleen de rand.

De lettertypes staan in `fonts`: Code Pro (Intermix), Museo (IJzersterk), Noto Sans (Pimmix) en Montserrat (EZ-Mix, de variabele versie als `Montserrat.ttf`). Ze staan niet in git, wel op de NAS. De logo's per merk staan als `logo-<merk>-wit.png` en `logo-<merk>-kleur.png` naast het programma.

Soorten dia's, allemaal in de huisstijl en met vloeiende animaties:

- **Nieuws**: kopje, titel, korte tekst, eventueel een foto en een QR-code.
- **Evenement**: naam, datum, tijd, plaats, tekst, een foto of video en een QR-code (bijvoorbeeld om je aan te melden). Toont "Vandaag", "Morgen" of "Over 5 dagen" en verdwijnt vanzelf na de dag zelf.
- **Verjaardag**: naam en verjaardag. Komt alleen op de dag zelf in beeld, standaard elk jaar. Zet alle verjaardagen in één map, dan regelt het zich vanzelf.
- **Welkom**: voor bezoek, met het logo van de bezoeker en een achtergrondfoto. Zet onder **Wanneer en waar** de dag van het bezoek.
- **Vacature**: functie, tot vijf punten en een QR-code naar de vacature.
- **Cijfers**: drie getallen die in beeld optellen, zoals 1.250 of 98%.
- **Agenda**: vult zichzelf met de eerstvolgende vier evenementen. Niets gepland? Dan slaat de tv hem over.
- **Tekst**: één korte boodschap, met eventueel een QR-code. De kleur kies je onder **Stijl**.
- **Referentie**: quote van een klant met naam, functie, bedrijf en eventueel een foto of logo.
- **Weer**: het actuele weer in Sliedrecht en de komende drie dagen.
- **Aftellen**: telt live af naar een datum en tijd, in dagen, uren, minuten en seconden. Verdwijnt de dag erna vanzelf.
- **Klok**: een grote klok met de datum, een groet en het weer van nu.
- **Fotomuur**: tot vijf foto's tegelijk in een collage, met tegels die steeds van foto wisselen. Kies zelf foto's, of **Willekeurig uit het fotoarchief**: elke dag 40 andere foto's uit `Marketing\001-Intermix\Foto's (uitjes, overig etc.)`, verkleind en eerlijk verdeeld over de mappen. Mappen met *pand* of *verven* in de naam worden overgeslagen.
- **Vandaag**: vult zichzelf met wie er jarig is, de evenementen van vandaag, de bezoekers en het weer.
- **Live nieuws**: de laatste koppen, elk half uur ververst. Kies NOS algemeen, binnenland, economie, tech of sport, of Tweakers. Elke ronde een ander bericht. Zonder internet slaat de tv hem over.
- **PowerPoint**: elke dia van een PowerPoint los in beeld (verborgen dia's worden overgeslagen). Upload de `.pptx` met de knop in de editor.
- **Kalender**: weeknummer, datum, de maand met vandaag gemarkeerd, hoeveel dagen tot het weekend en de volgende bijzondere dag. Vult zichzelf.
- **Daglicht**: zon op, zon onder, hoe lang het licht is en het verschil met gisteren, met de zon op de plek van nu. Vult zichzelf.
- **Feestdagen**: alleen in beeld in de dagen voor een feest- of bijzondere dag (Koningsdag, Pasen, Kerst, zomer- en wintertijd en meer), met de datum en een korte groet. Per dag uit te zetten.
- **Weekend**: alleen op vrijdag (standaard vanaf 12.00 uur): "Fijn weekend!" met het weer voor zaterdag en zondag.
- **Wist je dat**: typ een paar weetjes, één per regel; elke ronde komt het volgende in beeld.
- **Afbeelding of video**: een bestand uit de map.
- **Drie foto's**: drie foto's of video's naast elkaar, met een onderschrift eronder. Laat er één leeg voor twee naast elkaar; zonder kopje en titel worden de foto's groter.
- **Grote foto**: één foto over het hele scherm met een kopje, titel en korte tekst linksonder.
- **Nieuwe collega**: naam, functie, een paar weetjes en een ronde foto.
- **Stappenplan**: drie of vier genummerde stappen. Typ per regel `Kop: uitleg`.
- **Lijst**: tot acht punten; vanaf vijf punten in twee kolommen.
- **Vergelijken**: twee kolommen met elk een kop en punten, zoals eerst en nu. Rechts krijgt de accentkleur.
- **Tijdlijn**: tot vijf momenten op een lijn. Typ per regel `Jaar: wat er gebeurde`.
- **Programma**: tijden met wat er dan gebeurt, zoals `09.30 Opening`. Tot zeven regels.
- **Quiz**: een vraag met eventueel drie keuzes. Na ruim de helft van de tijd komt het antwoord in beeld (typ A, B, C of het antwoord zelf).
- **Logo's**: tot acht logo's van klanten of partners, elk op een wit vlak.
- **Webpagina**: een website, live over het hele scherm. Kies onder **Wanneer en waar** op welke tv's hij komt; zo krijgt elke tv zijn eigen pagina's. Zie *Webpagina's* hieronder.

**Mappen.** Met **Nieuwe map** maak je groepen, zoals Evenementen, Verjaardagen, Concepten of Over Pimmix. De tv speelt de mappen van boven naar beneden. Klik op een map om hem een naam en een stijl te geven, uit te zetten (alle dia's erin gaan dan in één keer van de tv) of alleen op bepaalde tv's te tonen. Sleep dia's of gebruik de pijltjes; bovenaan of onderaan een map schuift een dia met de pijltjes naar de map ernaast.

**Op welke tv's.** Per dia en per map kies je *Alle tv's* of *Alleen de tv's die ik kies*. Een tv verschijnt in die lijst na zijn eerste start.

**Wanneer.** Per dia kies je *Altijd* of *Alleen in een bepaalde periode* (van en tot en met, eventueel met een tijd). Onderaan staat in één zin wat er gebeurt, bijvoorbeeld "Deze dia komt van 15 dec tot en met 19 dec in beeld, op alle tv's." Hoe lang een dia in beeld blijft, staat onder **Inhoud**. De tv bekijkt dit elke ronde opnieuw, dus een dia "vanaf 14.00 uur" verschijnt ook echt om 14.00 uur.

Met **Uploaden** zet je een foto, logo of video direct in de map. Klik **Op de tv zetten** (of Ctrl+S); binnen een minuut staat het op de tv's. Onder in beeld staan altijd het logo, de temperatuur en de tijd.

De vorige versie wordt bij elk opslaan bewaard als `~dias-vorige.json` in de map.

### Andere dia's per tv

Elke tv maakt bij de eerste start zelf een map aan: `Per tv\<pc-naam>` in de map met presentaties (bijvoorbeeld `Per tv\IM-JACHTZAAL`).

- Staat er niets in die map, dan speelt de tv de gedeelde dia's (de map zelf).
- Staan er dia's, foto's of video's in, dan speelt de tv alleen die.
- In de editor kies je bovenaan **Dia's voor**: *Alle tv's* of één tv. **Op de tv zetten** gaat dan naar die map.
- Haal je alle dia's van een tv weg en zet je dat op de tv, dan speelt die tv weer de gedeelde dia's.

### Webpagina's

Bijna elke website weigert zich in een andere pagina te laten tonen (intermix.nl, NOS, Buienradar, Power BI). Kies per dia een **Weergave**:

- **Live en vloeiend** (standaard): de echte pagina staat in de dia, met alles wat beweegt en video op volle snelheid. De speler start daarvoor met een debugpoort en het programma haalt de weigering uit het antwoord van de website, alleen voor pagina's binnen een dia. De speler onthoudt geen cookies of inlog (hij draait privé). Cookiemeldingen verbergt de tv zelf, zonder iets te accepteren: bekende meldingen op naam en verder elk vastgezet blok dat over cookies gaat. Ook de schuifbalk en het reCAPTCHA-merkje vallen weg.
- **Met bewaarde inlog en cookies**: de tv laadt de pagina in een onzichtbare Edge en maakt er elke seconde een beeld van (`web-beeld.jpg` in de programmamap). Bewegend beeld en video lopen daardoor schokkerig. Kies dit voor pagina's waar je moet inloggen, zoals Power BI.

Bij **Live** kun je de pagina ook automatisch laten scrollen (schuifje **Automatisch naar beneden scrollen**, van langzaam tot snel): hij schuift vloeiend naar beneden, wacht onderaan even, glijdt terug naar boven en begint opnieuw. Geef de dia genoeg seconden voor de hele pagina.

In beide gevallen komt er geen extra venster in beeld, en bladeren met de pijltjes of een presenter werkt gewoon. Klikken of scrollen op de pagina kan niet.

- De onzichtbare Edge (weergave met bewaarde inlog) heeft een eigen profiel (`edge-web` in de programmamap) dat cookies en inlogs bewaart. Moet er een cookiemelding weg of moet je inloggen: open op die tv de instellingen en klik onderaan **Webpagina's voorbereiden**. Er opent een gewoon Edge-venster met de eerste webpagina; accepteer of log in en sluit het venster.
- Zonder internet slaat de tv de dia over. Tot de pagina er is, staat de laadpagina met de titel in beeld.
- Is de volgende dia een live webpagina, dan laadt de tv hem al onzichtbaar tijdens de dia ervoor. Zo staat hij er meteen; het scrollen begint pas als hij in beeld is.

### Vergaderruimte

De dia **Vergaderruimte** (onder Vult zichzelf) laat zien wie de ruimte nu heeft, of wie er straks komt, met de volgende vergaderingen van vandaag eronder.

- **Agenda-link**: een gepubliceerde agenda (iCal/ICS, ook `webcal://`). In Outlook op het web: Instellingen, Agenda, Gedeelde agenda's, Een agenda publiceren. Voor de agenda van een vergaderruimte zelf moet IT dat regelen. De tv haalt de link elke 5 minuten op (en meteen als er een nieuwe link in de dia's staat) en schrijft de afspraken naar `vergaderingen.js`. Terugkerende afspraken, tijdzones en geannuleerde afspraken gaan goed; afspraken van een hele dag tellen niet mee.
- **Vergaderingen** met datum en tijd zet je in de dia zelf, elk met eigen icoon (logo) en achtergrondfoto. Zonder datum is een regel uiterlijk voor afspraken uit de agenda: staat de naam in de titel van een afspraak, dan krijgt die afspraak dat icoon, die achtergrond en die gast.
- Een vergadering komt een instelbaar aantal minuten van tevoren in beeld (standaard 30). Is er vandaag niets, dan slaat de tv de dia over, of laat hij zien dat de ruimte vrij is.

### Wachtwoord bij stoppen

Staat aan (`Vergrendelen=ja`). Stopt de presentatie omdat iemand de muis of het toetsenbord gebruikt, dan vergrendelt de pc. De pc vergrendelt eerst en sluit de presentatie pas daarna, zodat het bureaublad er niet even tussendoor te zien is. Niet bij presenteren en niet bij **Stoppen** in de instellingen.

- Een vergrendelde pc speelt niets: Windows laat op het vergrendelscherm geen programma's zien. De tv speelt weer zodra iemand inlogt en de pc daarna de wachttijd niet gebruikt.
- Bij een tv-pc die alleen dia's toont (met automatisch aanmelden) betekent dat: na een aanraking staat het aanmeldscherm in beeld tot iemand het wachtwoord typt. Zet het daar uit als dat niet de bedoeling is.

### Het Intermix-scherm en Windows buiten beeld

- Een tv-pc laat nooit het kale bureaublad zien als de diavoorstelling start, herstart (nieuwe dia's, een update) of stopt aan het eind van de schermtijd. Dan staat er een Intermix-scherm met het logo, de tijd en de datum. Na het opstarten zonder iemand achter de pc (automatisch aanmelden) staat dat scherm er ook, tot de diavoorstelling begint of iemand de muis of het toetsenbord gebruikt.
- **Windows-meldingen verbergen** (`WindowsStil=ja`, standaard op een tv-pc): geen meldingen van Windows en apps, geen tips en geen "laten we je apparaat verder instellen" over de dia's heen. Alleen voor het account van de tv; uitzetten in de instellingen zet de meldingen weer aan. Soms werkt het pas na opnieuw aanmelden.
- Edge laat in de speler geen balk "Pagina's herstellen" of vertaalbalk zien.
- `automatisch-aanmelden.cmd` stelt ook in dat Windows-updates de pc alleen buiten 06:00-20:00 herstarten, als de tv uit staat. Al eerder uitgevoerd op een tv-pc? Voer het nog een keer uit.

### Mappen door elkaar

In de editor staat boven de afspeellijst **Mappen spelen: op volgorde / door elkaar**. Bij *door elkaar* speelt de tv elke ronde de mappen in een andere volgorde (dezelfde map nooit twee keer achter elkaar); de dia's binnen een map blijven in hun eigen volgorde. Handig voor mappen per concept, zoals op de tv in de Jachtzaal: Intermix, Pimmix, EZ-Mix en IJzersterk, elk in hun eigen kleuren. *Alles afspelen* in de editor en het voorbeeld in de instellingen spelen dan ook door elkaar.

### Schermtijden

Buiten de schermtijden (standaard maandag tot en met vrijdag, 07:30 tot 18:00) start de tv niet en zet de pc het scherm uit zodra hij de wachttijd niet gebruikt is. Een presentatie die nog speelt stopt aan het eind van de schermtijd; presenteren en **Nu afspelen** gaan gewoon door. 's Ochtends gaat het scherm weer aan en start de diavoorstelling na de wachttijd.

- Stel de tijden en dagen in bij **Schermtijden** in de instellingen, of zet **Scherm altijd aan** aan (`SchermVan=`, `SchermTot=`, `SchermDagen=1,2,3,4,5`, `SchermAltijd=` in de ini; 1 is maandag, 7 is zondag). Over middernacht kan ook, bijvoorbeeld 18:00 tot 02:00.
- Raakt iemand de pc aan terwijl het scherm uit staat en staat **Wachtwoord bij stoppen** aan, dan vergrendelt de pc.
- Veel tv's gaan na een tijd zonder beeld zelf in stand-by. Gaat een LG-tv 's ochtends niet vanzelf aan, zet dan op de tv zelf een aan/uit-timer (in het menu van de tv onder de tijd- of timerinstellingen) op dezelfde tijden.

### De map met dia's verhuizen

Verhuist de map `Intermix TV` naar een andere plek, dan hoef je niet langs de tv's:

1. Open de oude `IntermixTV-programma` en start daar `verhuis.cmd "\\nieuwe\plek\Intermix TV"` (in een opdrachtprompt).
2. Dat kopieert alles naar de nieuwe map en zet in de oude map een briefje `VERHUISD.txt` met het nieuwe adres. Elke tv en editor-pc leest dat binnen een paar minuten en kijkt voortaan in de nieuwe map, ook voor updates. Het logboek meldt *Map verhuisd*.
3. Pas op je eigen pc `PubliceerNaar=` en `SpiegelNaar=` aan.
4. Laat de oude map (met het briefje) staan tot alle tv's in hun logboek *Map verhuisd* hebben, en ruim hem daarna op.

Kopieer zo'n map dus, en verplaats hem niet: met de oude map verdwijnt ook het briefje.

### Twee mappen gelijk houden

Met `SpiegelNaar=` in IntermixTV.ini kopieert die pc elke minuut alle dia's en bestanden (ook `Per tv`) uit de Bron-map naar een tweede map. Dat werkt in één richting: bewerk alleen de Bron-map, want wijzigingen in de spiegelmap worden overschreven. Zet dit op één pc, bijvoorbeeld die van marketing; tv-pc's krijgen het nooit mee.

Met `PubliceerNaar=` publiceert `publiceer.cmd` het programma naar meerdere mappen tegelijk (gescheiden door `|`).

### Presentaties maken in de editor

Kies in de editor onder **Nieuwe dia** voor **Nieuwe presentatie maken**. Dat is een map die niet vanzelf op de tv komt. Zet er dia's in met **Nieuwe dia**, uit dezelfde sjablonen en in elk merk. Een bestaande map maak je een presentatie onder **Hoe deze map speelt**: *Alleen om te presenteren*.

Presenteren doe je in de instellingen van de tv, onder **Presenteren**. De tv toont dan alle dia's uit de map die aan staan, op volgorde, en wacht op de pijltjes of de presenter. Wil je een presentatie toch als diavoorstelling laten lopen, kies hem dan bij **Alleen bepaalde mappen**.

### PowerPoint

Kies in de editor **Nieuwe dia**, dan **PowerPoint** en daarna **PowerPoint uploaden**. De pc met PowerPoint (`Converteren=ja`) maakt van elke dia een afbeelding (`<naam>.dia-01.png`, `-02`, …), meestal binnen een paar minuten. Daarna:

- speelt hij mee in de diavoorstelling, dia voor dia;
- kun je hem per tv als schermbeveiliging kiezen (instellingen, **Wat speelt er**);
- kun je ermee presenteren (instellingen, **PowerPoint**) en bladeren met een presenter.

Sluit PowerPoint na het opslaan: zolang de presentatie open staat, wordt hij niet omgezet. De omzet-pc maakt er ook nog een video van; zet `PowerPointAlsVideo=nee` in de ini om dat over te slaan.

Zolang er nog geen dia's zijn gemaakt, speelt de tv alle video's en afbeeldingen uit de map op alfabetische volgorde.

## Hoe het werkt

- `Converteren=ja` (alleen op één pc met PowerPoint): zet elke `.pptx` in de bronmap en in de mappen per tv automatisch om naar losse dia's (`.dia-01.png`, …) en een `.mp4`. De tv-pc's hebben daardoor zelf geen PowerPoint nodig.
- `Schermbeveiliging=alles|mappen|powerpoint|bestand` met `SchermMappen=` (map-id's, komma's ertussen), `SchermPowerPoint=` en `Afspelen=`: wat deze tv speelt. Zet je dit in de instellingen, dan hoeft de ini niet open.
- Fotofeed (alleen op de omzet-pc): `FotoMap=` (de fotomap), `FotoUitsluiten=pand,verven` (woorden in map- of bestandsnamen die overgeslagen worden), `FotoAantal=40` en `FotoPixels=1600` (langste kant). Elke dag zet die pc de verkleinde foto's in `<Bron>\Fotofeed`; de tv's kopiëren die map. Zo gaan de zware originelen nooit naar de tv's.
- `Nieuws=ja` haalt elk half uur de NOS-feeds (algemeen, binnenland, economie, tech, sport) en Tweakers op. Een andere feed voor algemeen: `NieuwsFeed=` en `NieuwsBron=`. Er gaat niets van de pc mee, alleen een gewone aanvraag.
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
2. Open `\\intermix-nas\Kapstok\Intermix TV` in de Verkenner.
3. Dubbelklik **Intermix TV installeren** (het beeldscherm-icoon; Windows toont bij een snelkoppeling op de NAS geen eigen iconen). Er opent een zwart venster dat vraagt wat de pc doet: typ **1** voor een tv-scherm of **2** voor een pc waarop alleen dia's gemaakt worden. Het programma komt in `%USERPROFILE%\IntermixTV`, start voortaan automatisch na het inloggen en speelt de dia's uit de NAS-map. Beheerdersrechten zijn niet nodig.

De instellingen in die map zijn al goed voor een tv-pc (NAS als bron, PowerPoint niet omzetten, 5 minuten wachttijd). `publiceer.cmd` zet ze daar neer.

De snelkoppeling start `installeer.cmd` in `IntermixTV-programma`; `publiceer.cmd` maakt hem opnieuw aan. Opnieuw installeren is niet nodig voor updates: die komen vanzelf binnen.

Weghalen: `verwijder.cmd` in `IntermixTV-programma`.

> Een installatieprogramma met een eigen venster (branch `html-installer`) werkt, maar Bitdefender stopt en verwijdert het zodra het zichzelf installeert. Pas te gebruiken met een uitzondering in GravityZone of een ondertekend programma.

### Checklist nieuwe tv

1. **Intermix TV installeren**, keuze 1 (zie hierboven). In de instellingen staat bovenaan de naam van de pc; die gebruik je onder **Wanneer en waar** om dia's alleen op deze tv te zetten.
2. **Automatisch aanmelden** instellen (zie hieronder), zodat de tv na een stroomstoring of update vanzelf weer speelt.
3. **Wachtwoord bij stoppen**: aan als er mensen aan de pc komen, uit als de tv alleen dia's toont.
4. **Schermtijden** kiezen en op de tv zelf de aan/uit-timer op dezelfde tijden zetten.
5. Heeft deze tv webpagina's, klik dan **Webpagina's voorbereiden** en meld je aan of accepteer de cookies.
6. Test: **Nu afspelen**, dan de muis bewegen. Kijk in `IntermixTV-programma\logboeken\<pc-naam>.txt` of de pc meldt.

### Wachthond

Een tv-pc stelt bij het starten zelf een geplande taak *IntermixTV wachthond* in (zonder beheerdersrechten). Die kijkt elke 5 minuten of Intermix TV nog draait: is het gestopt of gecrasht, dan start hij het opnieuw; reageert het al een kwartier niet, dan wordt het herstart. Is Intermix TV bewust afgesloten via **Afsluiten**, dan laat de wachthond het met rust tot de pc opnieuw opstart. Een vastgelopen speler (Edge) wordt na een halve minuut ook opnieuw gestart. `verwijder.cmd` haalt de taak weg.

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

Daarnaast meldt elke tv zich elke minuut in `<pc-naam>.json` (speelt hij, vergrendeld, welke dia, versie, laatste regels uit het logboek) en, als hij speelt, met een klein beeld van het scherm in `<pc-naam>.jpg`. De speler heeft daarvoor altijd een debugpoort, alleen op die pc bereikbaar. In de editor staat dat overzicht onder **Tv's**; het bolletje op die knop wordt oranje of rood als een tv vergrendeld is of zich al een paar minuten niet meldt.

## Voorwaarden op de tv-pc

- De pc logt automatisch in en gaat tijdens kantooruren niet in slaapstand.
- Geen automatische schermvergrendeling, anders staat het vergrendelscherm voor de presentatie.
- De tv start op de pc-ingang en heeft een aan- en uit-timer (instellingen op de tv zelf).

## Testen

- `IntermixTV.exe /nu` start de presentatie meteen (raak de muis aan om te stoppen).
- `IntermixTV.exe /instellingen` start met het instellingenvenster open.
- `IntermixTV.exe /editor` opent de dia-editor.
- `IntermixTV.exe /sync` zet om en kopieert één keer, zonder af te spelen.
