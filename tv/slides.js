/* Intermix TV: dia-sjablonen in de huisstijl.
   Gedeeld door player.html (de tv) en editor.html (de voorvertoning in de editor).
   Alle maten zijn in cqw/cqh: procenten van het podium, zodat het op elke schermgrootte klopt. */
(function () {
  const IX = window.IX = {};

  // ---------- Stijl ----------
  const css = `
  @font-face { font-family: "Intermix Kop"; font-weight: 700; src: local("Code Pro Bold LC"), url("fonts/CodeProBoldLC.otf"); }
  @font-face { font-family: "Intermix Kop"; font-weight: 800; src: local("Code Pro Black LC"), url("fonts/CodeProBlackLC.otf"); }
  @font-face { font-family: "Museo"; font-weight: 300; src: local("Museo 300"), local("Museo300-Regular"), url("fonts/Museo300.otf"); }
  @font-face { font-family: "Museo"; font-weight: 700; src: local("Museo 700"), local("Museo700-Regular"), url("fonts/Museo700.otf"); }
  @font-face { font-family: "Museo"; font-weight: 800 900; src: local("Museo 900"), url("fonts/Museo900.otf"); }
  @font-face { font-family: "Noto Sans"; font-weight: 100 900; src: url("fonts/NotoSans.ttf"); }
  @font-face { font-family: "Montserrat"; font-weight: 100 900; src: local("Montserrat"), url("fonts/Montserrat.ttf"); }
  .ix-stage { position: relative; overflow: hidden; container-type: size; background: #06272E; }

  /* Kleuren per merk (rollen). Intermix is de standaard; .ix-p-<merk> zet een ander merk. */
  .ix-slide { --dark: #06272E; --ondark: #fff; --labdark: #00AEC7;
              --mid: #265566; --onmid: #fff; --labmid: #00AEC7;
              --paper: #fff; --paper2: #F6F6F6; --ink: #06272E; --lablight: #00AEC7;
              --brand: #00AEC7; --onbrand: #06272E; --labbrand: #06272E; --barbrand: #FE931F; --namebrand: #fff; --chipbrand: #FE931F; --onchipbrand: #06272E;
              --hl: #FE931F; --onhl: #06272E; --barhl: #fff;
              --kop: "Intermix Kop", "Segoe UI", Arial, sans-serif; --kopw: 700; --body: "Work Sans", "Segoe UI", Arial, sans-serif; --bodyw: 300; }
  .ix-p-pimmix { --dark: #160C3B; --labdark: #EF3E7B; --mid: #38246D; --labmid: #EF3E7B;
                 --paper: #fff; --paper2: #E6EBEF; --ink: #0F0829; --lablight: #EF3E7B;
                 --brand: #522AC1; --onbrand: #fff; --labbrand: #fff; --barbrand: #EF3E7B; --namebrand: #fff; --chipbrand: #EF3E7B; --onchipbrand: #fff;
                 --hl: #EF3E7B; --onhl: #fff; --barhl: #fff;
                 --kop: "Noto Sans", "Segoe UI", Arial, sans-serif; --kopw: 900; --body: "Noto Sans", "Segoe UI", Arial, sans-serif; --bodyw: 300; }
  .ix-p-ezmix { --dark: #000; --labdark: #00A9C6; --mid: #2A2A2A; --labmid: #00A9C6;
                --paper: #fff; --paper2: #F4F4F4; --ink: #000; --lablight: #D43A1E;
                --brand: #00A9C6; --onbrand: #000; --labbrand: #000; --barbrand: #D43A1E; --namebrand: #fff; --chipbrand: #D43A1E; --onchipbrand: #fff;
                --hl: #D43A1E; --onhl: #fff; --barhl: #fff;
                --kop: "Montserrat", "Segoe UI", Arial, sans-serif; --kopw: 900; --body: "Montserrat", "Segoe UI", Arial, sans-serif; --bodyw: 300; }
  .ix-p-ijzersterk { --dark: #282961; --labdark: #ED722C; --mid: #1D1D1B; --labmid: #ED722C;
                     --paper: #fff; --paper2: #F6F6F6; --ink: #282961; --lablight: #ED722C;
                     --brand: #ED722C; --onbrand: #1D1D1B; --labbrand: #282961; --barbrand: #282961; --namebrand: #fff; --chipbrand: #282961; --onchipbrand: #fff;
                     --hl: #ED722C; --onhl: #1D1D1B; --barhl: #282961;
                     --kop: "Museo", "Segoe UI", Arial, sans-serif; --kopw: 900; --body: "Museo", "Segoe UI", Arial, sans-serif; --bodyw: 300; }

  /* Ondergrond van een dia (uitvoering): donker, midden, licht, merkkleur of accent.
     g = ondergrond, gfg = tekst, glab = kopjes, gbar = streepje, card = kaartjes erop, chip = datumblok en accenten. */
  .ix-gd { --g: var(--dark); --gfg: var(--ondark); --glab: var(--labdark); --gbar: var(--hl); --card: var(--mid); --cardfg: var(--onmid); --cardlab: var(--labmid); --chip: var(--hl); --onchip: var(--onhl); --gname: var(--gfg); }
  .ix-gm { --g: var(--mid); --gfg: var(--onmid); --glab: var(--labmid); --gbar: var(--hl); --card: var(--dark); --cardfg: var(--ondark); --cardlab: var(--labdark); --chip: var(--hl); --onchip: var(--onhl); --gname: var(--gfg); }
  .ix-gl { --g: var(--paper); --gfg: var(--ink); --glab: var(--lablight); --gbar: var(--hl); --card: var(--dark); --cardfg: var(--ondark); --cardlab: var(--labdark); --chip: var(--hl); --onchip: var(--onhl); --gname: var(--gfg); }
  .ix-gb { --g: var(--brand); --gfg: var(--onbrand); --glab: var(--labbrand); --gbar: var(--barbrand); --card: var(--dark); --cardfg: var(--ondark); --cardlab: var(--labdark); --chip: var(--chipbrand); --onchip: var(--onchipbrand); --gname: var(--namebrand); }
  .ix-gh { --g: var(--hl); --gfg: var(--onhl); --glab: var(--onhl); --gbar: var(--barhl); --card: var(--dark); --cardfg: var(--ondark); --cardlab: var(--labdark); --chip: var(--dark); --onchip: var(--ondark); --gname: var(--gfg); }

  .ix-slide { position: absolute; inset: 0; opacity: 0;
              transition: opacity var(--trs, .9s) cubic-bezier(.2,.7,.2,1), transform var(--trs, .9s) cubic-bezier(.65,0,.35,1);
              font-family: var(--body); font-weight: var(--bodyw); color: var(--gfg, #fff); background: var(--g, #06272E); overflow: hidden; }
  .ix-slide.on { opacity: 1; }
  .ix-slide.out { opacity: 0; transition-delay: .25s; }

  /* Overgangen tussen dia's (zonder klasse: vervagen) */
  .ix-tr-schuif { opacity: 1; transform: translateX(100%); }
  .ix-tr-omhoog { opacity: 1; transform: translateY(100%); }
  .ix-tr-zoom { transform: scale(1.12); }
  .ix-tr-schuif.on, .ix-tr-omhoog.on, .ix-tr-zoom.on { transform: none; }
  .ix-tr-schuif.out { opacity: 1; transform: translateX(-100%); transition-delay: 0s; }
  .ix-tr-omhoog.out { opacity: 1; transform: translateY(-100%); transition-delay: 0s; }
  .ix-tr-zoom.out { transform: scale(.94); transition-delay: 0s; }
  .ix-tr-geen, .ix-tr-geen.out { transition: none; }

  /* Eigen achtergrond achter elke dia, met een laag in de ondergrondkleur om te dimmen */
  .ix-hasbg { isolation: isolate; }
  .ix-bgown { position: absolute; inset: 0; z-index: -1; overflow: hidden; }
  .ix-bgown > div, .ix-bgown img, .ix-bgown video { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; }
  .ix-bgown .ix-bgdim { background: var(--g); }

  /* Logo op een eigen plek */
  .ix-cl { position: absolute; z-index: 6; height: 4.6cqh; }
  .ix-p-ijzersterk .ix-cl { height: 8cqh; }
  .ix-p-ezmix .ix-cl { height: 5.6cqh; }
  .ix-cl-lb { left: 6cqw; top: 5cqh; } .ix-cl-rb { right: 6cqw; top: 5cqh; }
  .ix-cl-lo { left: 6cqw; bottom: 5cqh; } .ix-cl-ro { right: 6cqw; bottom: 5cqh; }
  .ix-logo-moved .ix-foot { justify-content: flex-end; }
  .ix-logo-moved.ix-logo-ro .ix-foot { justify-content: flex-start; }
  .ix-logo-geen .ix-foot img.ix-logo { visibility: hidden; }

  /* Het hele scherm: dia's, klok in een hoek en een nieuwsregel onderin */
  .ix-area { position: absolute; inset: 0; }
  .ix-hastick > .ix-area { bottom: 6.4cqmin; }
  .ix-corner { position: absolute; z-index: 30; display: flex; align-items: center; gap: 1.2cqmin; padding: 1.1cqmin 2.2cqmin;
               border-radius: 6cqmin; background: rgba(6,39,46,.78); color: #fff; font: 500 2.6cqmin/1 "Segoe UI", Arial, sans-serif;
               font-variant-numeric: tabular-nums; white-space: nowrap; }
  .ix-corner svg { width: 3.2cqmin; height: 3.2cqmin; }
  .ix-corner .ix-sep { width: .3cqmin; height: 2.4cqmin; background: rgba(255,255,255,.35); }
  .ix-c-lb { left: 2.5cqmin; top: 2.5cqmin; } .ix-c-rb { right: 2.5cqmin; top: 2.5cqmin; }
  .ix-c-lo { left: 2.5cqmin; bottom: 2.5cqmin; } .ix-c-ro { right: 2.5cqmin; bottom: 2.5cqmin; }
  .ix-hastick > .ix-c-lo, .ix-hastick > .ix-c-ro { bottom: 8.9cqmin; }
  .ix-ticker { position: absolute; left: 0; right: 0; bottom: 0; height: 6.4cqmin; z-index: 30; display: flex; align-items: center; overflow: hidden;
               background: #06272E; color: #fff; font: 400 2.7cqmin/1 "Segoe UI", Arial, sans-serif; }
  .ix-ticker .ix-tlabel { flex: none; align-self: stretch; display: flex; align-items: center; padding: 0 2.4cqmin; background: #FE931F; color: #06272E;
                          font-weight: 600; position: relative; z-index: 1; }
  .ix-ticker .ix-tview { flex: 1; overflow: hidden; height: 100%; display: flex; align-items: center; }
  .ix-ticker .ix-track { display: flex; white-space: nowrap; will-change: transform; animation: ixTick var(--tkd, 60s) linear infinite; }
  .ix-ticker .ix-track span { padding: 0 2.4cqmin; display: flex; align-items: center; }
  .ix-ticker .ix-track span::after { content: ""; width: 1cqmin; height: 1cqmin; border-radius: 50%; background: #00AEC7; margin-left: 4.8cqmin; }
  @keyframes ixTick { to { transform: translateX(-50%); } }
  .ix-kop { font-family: var(--kop); font-weight: var(--kopw); line-height: 1; }

  /* Binnenkomst: elementen schuiven na elkaar omhoog in beeld */
  .ix-a { opacity: 0; transform: translateY(4cqh); }
  .ix-slide.on .ix-a { animation: ixUp 1s cubic-bezier(.2,.7,.2,1) forwards; animation-delay: calc(var(--d, 0) * .14s + .35s); }
  .ix-slide.out .ix-a { animation: ixOut .5s ease-in forwards; animation-delay: 0s; }
  @keyframes ixUp { to { opacity: 1; transform: none; } }
  @keyframes ixOut { from { opacity: 1; transform: none; } to { opacity: 0; transform: translateY(-2cqh); } }
  .ix-bar { height: .9cqh; width: 9cqw; border-radius: 1cqh; background: var(--gbar); transform: scaleX(0); transform-origin: left; }
  .ix-slide.on .ix-bar { animation: ixGrow .9s cubic-bezier(.2,.7,.2,1) forwards; animation-delay: calc(var(--d, 0) * .14s + .5s); }
  @keyframes ixGrow { to { transform: scaleX(1); } }
  .ix-kb { animation: ixKb var(--dur, 12s) linear forwards; transform-origin: 60% 50%; }
  @keyframes ixKb { from { transform: scale(1.03); } to { transform: scale(1.14); } }
  .ix-progress { position: absolute; left: 0; bottom: 0; height: .5cqh; width: 100%; background: var(--glab); transform: scaleX(0); transform-origin: left; opacity: .9; }
  .ix-slide.on .ix-progress { animation: ixGrowLin var(--dur, 12s) linear forwards; }
  @keyframes ixGrowLin { to { transform: scaleX(1); } }

  /* Balk onderin met logo, klok en weer */
  .ix-foot { position: absolute; left: 6cqw; right: 6cqw; bottom: 5cqh; display: flex; align-items: center; justify-content: space-between; }
  .ix-foot img { height: 4.6cqh; }
  .ix-foot .ix-now { display: flex; align-items: center; gap: 1.6cqw; font-size: 2.2cqw; font-weight: 400; color: var(--gfg); }
  .ix-foot .ix-now svg { width: 3.2cqw; height: 3.2cqw; }
  .ix-light .ix-foot .ix-now svg [fill="#fff"], .ix-light .ix-cur svg [fill="#fff"], .ix-light .ix-wx svg [fill="#fff"] { fill: #B9C7CA; }
  .ix-p-ijzersterk .ix-foot img { height: 8cqh; margin-bottom: -1.6cqh; }
  .ix-p-ezmix .ix-foot img { height: 5.6cqh; }

  /* Nieuws */
  .ix-nieuws .ix-photo { position: absolute; top: 0; bottom: 0; right: 0; width: 46%; overflow: hidden; }
  .ix-nieuws .ix-photo img { width: 100%; height: 100%; object-fit: cover; }
  .ix-nieuws .ix-photo::after { content: ""; position: absolute; inset: 0; background: linear-gradient(90deg, var(--g) 0%, transparent 22%); }
  .ix-nieuws .ix-body { position: absolute; left: 6cqw; top: 15cqh; width: 46cqw; }
  .ix-nieuws.ix-noimg .ix-body { width: 74cqw; }
  .ix-label { font-size: 2.3cqw; color: var(--glab); }
  .ix-title { font-size: 5.6cqw; margin-top: 3cqh; }
  .ix-noimg .ix-title { font-size: 6.6cqw; }
  .ix-text { font-size: 2.2cqw; line-height: 1.45; margin-top: 4.5cqh; color: color-mix(in srgb, var(--gfg) 88%, transparent); white-space: pre-line; }
  .ix-nieuws .ix-bar { margin-top: 4.5cqh; }
  .ix-mark { position: absolute; right: -5cqw; bottom: -16cqh; height: 88cqh; opacity: .1; }

  /* Referentie */
  .ix-referentie .ix-body { position: absolute; left: 6cqw; top: 13cqh; width: 58cqw; }
  .ix-referentie.ix-noimg .ix-body { width: 80cqw; }
  .ix-quote-mark { font-size: 16cqw; line-height: .7; color: var(--glab); height: 9cqw; }
  .ix-quote { font-size: 3.7cqw; line-height: 1.12; margin-top: 2cqh; color: var(--gfg); }
  .ix-who { margin-top: 5cqh; font-size: 2.2cqw; color: color-mix(in srgb, var(--gfg) 80%, transparent); }
  .ix-who b { font-weight: 600; color: var(--gfg); }
  .ix-who .ix-firm { color: var(--glab); font-weight: 600; }
  .ix-referentie .ix-circle { position: absolute; right: 7cqw; top: 50%; width: 26cqw; height: 26cqw; margin-top: -15cqw; border-radius: 50%;
                               background: var(--paper2); overflow: hidden; display: flex; align-items: center; justify-content: center; }
  .ix-referentie .ix-circle img { width: 100%; height: 100%; object-fit: cover; }
  .ix-referentie .ix-circle.ix-logo img { width: 70%; height: 70%; object-fit: contain; }
  .ix-referentie .ix-ring { position: absolute; right: 5cqw; top: 50%; width: 30cqw; height: 30cqw; margin-top: -17cqw; border-radius: 50%; border: .5cqw solid var(--glab); opacity: .35; }

  /* Weer */
  .ix-weer .ix-body { position: absolute; left: 6cqw; top: 13cqh; right: 6cqw; }
  .ix-weer .ix-cur { display: flex; align-items: center; gap: 3cqw; margin-top: 5cqh; }
  .ix-weer .ix-cur svg { width: 15cqw; height: 15cqw; }
  .ix-weer .ix-temp { font-size: 13cqw; }
  .ix-weer .ix-desc { font-size: 3cqw; font-weight: 400; }
  .ix-weer .ix-wind { font-size: 2cqw; opacity: .8; margin-top: 1.5cqh; }
  .ix-weer .ix-days { display: flex; gap: 2cqw; margin-top: 6cqh; }
  .ix-weer .ix-day { background: var(--card); color: var(--cardfg); border-radius: 2cqw; padding: 2.4cqh 2cqw; width: 17cqw; display: flex; align-items: center; gap: 1.4cqw; }
  .ix-weer .ix-day svg { width: 5.4cqw; height: 5.4cqw; flex: none; }
  .ix-weer .ix-dn { font-size: 1.9cqw; font-weight: 600; }
  .ix-weer .ix-mm { font-size: 1.9cqw; margin-top: .6cqh; }
  .ix-weer .ix-mm span { opacity: .65; }
  .ix-weer .ix-credit { position: absolute; right: 6cqw; top: 6cqh; font-size: 1.1cqw; opacity: .55; }

  /* Afbeelding / video */
  .ix-media img, .ix-media video { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: contain; }
  .ix-media.ix-cover img, .ix-media.ix-cover video { object-fit: cover; }

  /* Welkom */
  .ix-welkom .ix-body { position: absolute; left: 8cqw; top: 50%; transform: translateY(-50%); width: 76cqw; }
  .ix-welkom .ix-hi { font-size: 4.4cqw; color: var(--glab); }
  .ix-welkom .ix-name { font-size: 7.6cqw; font-weight: 800; margin-top: 2cqh; }
  .ix-welkom .ix-bar { margin-top: 5cqh; }
  .ix-welkom .ix-sub { font-size: 2.6cqw; margin-top: 4cqh; font-weight: 400; }
  .ix-welkom .ix-toplogo { position: absolute; left: 8cqw; top: 7cqh; height: 6.5cqh; z-index: 1; }
  .ix-welkom .ix-bg { position: absolute; inset: 0; }
  .ix-welkom .ix-bg img { width: 100%; height: 100%; object-fit: cover; }
  .ix-welkom .ix-bg::after { content: ""; position: absolute; inset: 0; background: linear-gradient(90deg, color-mix(in srgb, var(--g) 94%, transparent) 0%, color-mix(in srgb, var(--g) 78%, transparent) 48%, color-mix(in srgb, var(--g) 35%, transparent) 100%); }
  .ix-welkom.ix-haslogo .ix-body { width: 50cqw; }
  .ix-guestlogo { position: absolute; right: 8cqw; top: 50%; width: 27cqw; height: 27cqw; margin-top: -13.5cqw; background: #fff; border-radius: 2cqw;
                  display: flex; align-items: center; justify-content: center; padding: 3.4cqw; box-sizing: border-box; }
  .ix-guestlogo img { max-width: 100%; max-height: 100%; object-fit: contain; }
  .ix-light .ix-guestlogo { box-shadow: 0 0 0 .15cqw rgba(0,0,0,.1); }

  /* Vergaderruimte (gebruikt de opbouw van Welkom) */
  .ix-vergadering .ix-body { top: 46%; }
  .ix-vergadering .ix-hi { font-size: 2.6cqw; font-weight: 600; display: flex; align-items: center; gap: 1.2cqw; }
  .ix-vergadering .ix-hi i { width: 1.3cqw; height: 1.3cqw; border-radius: 50%; background: var(--gbar); flex: none; }
  .ix-vergadering.ix-vrij .ix-hi i { background: transparent; box-shadow: inset 0 0 0 .25cqw var(--glab); }
  .ix-vergadering .ix-name { font-size: 6.6cqw; line-height: 1.05; }
  .ix-vergadering .ix-sub { font-size: 2.4cqw; font-variant-numeric: tabular-nums; }
  .ix-vergadering .ix-next { position: absolute; left: 8cqw; right: 8cqw; bottom: 7cqh; display: flex; gap: 1.6cqw; z-index: 1; }
  .ix-vergadering .ix-next div { flex: 0 1 26cqw; min-width: 0; border-top: .2cqw solid color-mix(in srgb, var(--gfg) 22%, transparent); padding-top: 1.6cqh; }
  .ix-vergadering .ix-next b { display: block; font-size: 1.6cqw; font-weight: 600; color: var(--glab); font-variant-numeric: tabular-nums; }
  .ix-vergadering .ix-next span { display: block; font-size: 1.9cqw; margin-top: .6cqh; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }

  /* Gedeeld: foto opzij, QR-code, datumblok */
  .ix-side { position: absolute; top: 0; bottom: 0; right: 0; width: 46%; overflow: hidden; }
  .ix-side img, .ix-side video { width: 100%; height: 100%; object-fit: cover; }
  .ix-side::after { content: ""; position: absolute; inset: 0; background: linear-gradient(90deg, var(--g) 0%, transparent 22%); }
  .ix-qr { position: absolute; right: 6cqw; bottom: 15cqh; width: 15cqw; background: #fff; border-radius: 1.4cqw; padding: 1cqw 1cqw 1.4cqh;
           display: flex; flex-direction: column; align-items: center; gap: .6cqh; box-shadow: 0 1cqh 3cqh rgba(0,0,0,.18); }
  .ix-qr svg { width: 100%; height: auto; display: block; }
  .ix-qr span { font-size: 1.25cqw; color: var(--ink); font-weight: 500; text-align: center; line-height: 1.2; }
  .ix-date { display: inline-flex; flex-direction: column; align-items: center; justify-content: center; background: var(--chip); color: var(--onchip);
             border-radius: 1.4cqw; padding: 1.4cqh 1.4cqw; min-width: 9cqw; box-sizing: border-box; }
  .ix-date b { font-family: var(--kop); font-size: 5cqw; line-height: 1; }
  .ix-date span { font-size: 1.7cqw; font-weight: 600; margin-top: .4cqh; }
  .ix-when { display: flex; align-items: center; gap: 2cqw; }
  .ix-pill { font-size: 1.8cqw; padding: .8cqh 1.4cqw; border: .2cqw solid var(--glab); color: var(--glab); border-radius: 99px; font-weight: 500; }
  .ix-meta { font-size: 2.2cqw; margin-top: 3cqh; color: var(--glab); font-weight: 500; }

  /* Evenement */
  .ix-evenement .ix-body { position: absolute; left: 6cqw; top: 11cqh; width: 46cqw; }
  .ix-evenement.ix-wide .ix-body { width: 62cqw; }
  .ix-evenement .ix-title { margin-top: 4cqh; }

  /* Verjaardag */
  .ix-verjaardag .ix-body { position: absolute; left: 6cqw; top: 50%; transform: translateY(-58%); width: 56cqw; }
  .ix-verjaardag.ix-noimg .ix-body { width: 80cqw; }
  .ix-verjaardag .ix-name { font-size: 8cqw; font-weight: 800; margin-top: 2.4cqh; color: var(--gname); }
  .ix-verjaardag .ix-text { color: var(--gfg); }
  .ix-verjaardag .ix-bar { margin-top: 4cqh; }
  .ix-portrait { position: absolute; right: 8cqw; top: 50%; width: 28cqw; height: 28cqw; margin-top: -16cqw; border-radius: 50%; overflow: hidden;
                 border: .7cqw solid #fff; box-sizing: border-box; background: #fff; }
  .ix-portrait img { width: 100%; height: 100%; object-fit: cover; }
  .ix-confetti i { position: absolute; top: -6cqh; width: 1cqw; height: 2cqh; border-radius: .3cqw; animation: ixFall linear infinite; }
  @keyframes ixFall { from { transform: translateY(0) rotate(0); } to { transform: translateY(116cqh) rotate(600deg); } }

  /* Vacature */
  .ix-vacature .ix-body { position: absolute; left: 6cqw; top: 12cqh; width: 46cqw; }
  .ix-vacature.ix-wide .ix-body { width: 62cqw; }
  .ix-vacature .ix-bar { margin-top: 4cqh; }
  .ix-tekst .ix-bar { margin-top: 4.5cqh; }
  .ix-list { list-style: none; margin: 4cqh 0 0; padding: 0; }
  .ix-list li { font-size: 2.3cqw; margin-top: 1.6cqh; padding-left: 2.8cqw; position: relative; font-weight: 400; line-height: 1.3; }
  .ix-list li::before { content: ""; position: absolute; left: 0; top: .45em; width: 1cqw; height: 1cqw; border-radius: 50%; background: var(--glab); }
  .ix-light .ix-qr { box-shadow: 0 0 0 .15cqw rgba(6,39,46,.12); }

  /* Cijfers */
  .ix-cijfers .ix-body { position: absolute; left: 6cqw; right: 6cqw; top: 13cqh; }
  .ix-figs { display: flex; margin-top: 9cqh; }
  .ix-fig { flex: 1; padding: 0 3cqw; border-left: .25cqw solid color-mix(in srgb, var(--gfg) 14%, transparent); min-width: 0; }
  .ix-fig:first-child { padding-left: 0; border-left: 0; }
  .ix-fig b { display: block; font-family: var(--kop); font-weight: var(--kopw); font-size: var(--figsize, 8.4cqw); line-height: 1; color: var(--glab); white-space: nowrap;
              font-variant-numeric: tabular-nums; white-space: nowrap; }
  .ix-fig span { display: block; font-size: 2.2cqw; margin-top: 2.4cqh; line-height: 1.3; }

  /* Agenda */
  .ix-agenda .ix-body { position: absolute; left: 6cqw; right: 6cqw; top: 10cqh; }
  .ix-rows { margin-top: 4.5cqh; display: flex; flex-direction: column; gap: 2cqh; }
  .ix-row { display: flex; align-items: center; gap: 2.4cqw; background: var(--card); color: var(--cardfg); border-radius: 1.6cqw; padding: 1.6cqh 1.8cqw; }
  .ix-row .ix-date { min-width: 7.4cqw; padding: .9cqh 1cqw; }
  .ix-row .ix-date b { font-size: 3.2cqw; }
  .ix-row .ix-date span { font-size: 1.3cqw; }
  .ix-row .ix-rt { font-family: var(--kop); font-weight: var(--kopw); font-size: 2.6cqw; line-height: 1.1; }
  .ix-row .ix-rm { font-size: 1.8cqw; color: var(--cardlab); margin-top: .8cqh; font-weight: 500; }
  .ix-row .ix-pill { margin-left: auto; font-size: 1.5cqw; border-color: var(--cardlab); color: var(--cardlab); }

  /* Aftellen */
  .ix-aftellen .ix-body { position: absolute; left: 6cqw; right: 6cqw; top: 12cqh; }
  .ix-count { display: flex; gap: 2cqw; margin-top: 7cqh; }
  .ix-count > div { background: var(--card); color: var(--cardfg); border-radius: 1.8cqw; width: 17cqw; padding: 3cqh 0 2.6cqh; text-align: center; }
  .ix-count b { display: block; font-family: var(--kop); font-weight: var(--kopw); font-size: 9cqw; line-height: 1; font-variant-numeric: tabular-nums; }
  .ix-count span { display: block; font-size: 1.9cqw; margin-top: 1.4cqh; color: var(--cardlab); font-weight: 500; }
  .ix-count > div:first-child { background: var(--chip); color: var(--onchip); }
  .ix-count > div:first-child span { color: var(--onchip); }
  .ix-aftellen .ix-done { font-size: 7cqw; margin-top: 6cqh; color: var(--gbar); }

  /* Klok */
  .ix-klok .ix-body { position: absolute; left: 6cqw; top: 50%; transform: translateY(-58%); }
  .ix-klok .ix-greet { font-size: 3cqw; color: var(--glab); }
  .ix-klok .ix-time { font-family: var(--kop); font-weight: 800; font-size: 19cqw; line-height: .95; margin-top: 2cqh; font-variant-numeric: tabular-nums; letter-spacing: -.02em; }
  .ix-klok .ix-time i { font-style: normal; animation: ixBlink 2s steps(1) infinite; }
  @keyframes ixBlink { 50% { opacity: .25; } }
  .ix-klok .ix-day { font-size: 3cqw; margin-top: 2cqh; font-weight: 400; }
  .ix-klok .ix-secs { height: .5cqh; width: 48cqw; background: color-mix(in srgb, var(--gfg) 12%, transparent); border-radius: 1cqh; margin-top: 4cqh; overflow: hidden; }
  .ix-klok .ix-secs div { height: 100%; background: var(--gbar); width: 0; transition: width .9s linear; }
  .ix-klok .ix-wx { position: absolute; right: 7cqw; top: 50%; transform: translateY(-50%); text-align: center; }
  .ix-klok .ix-wx svg { width: 17cqw; height: 17cqw; }
  .ix-klok .ix-wx b { display: block; font-family: var(--kop); font-size: 7cqw; }
  .ix-klok .ix-wx span { font-size: 2.2cqw; opacity: .8; }

  /* Fotomuur */
  .ix-wall { position: absolute; left: 2cqw; right: 2cqw; top: 3.5cqh; bottom: 15cqh; display: grid; gap: 1cqw;
             grid-template-columns: 2fr 1fr 1fr; grid-template-rows: 1fr 1fr; }
  .ix-wall .ix-tile { position: relative; overflow: hidden; border-radius: 1.2cqw; background: var(--card); }
  .ix-wall .ix-tile:first-child { grid-row: span 2; }
  .ix-wall .ix-tile img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; transition: opacity 1.2s ease; }
  .ix-wall.ix-n1 { grid-template-columns: 1fr; grid-template-rows: 1fr; }
  .ix-wall.ix-n2 { grid-template-columns: 1fr 1fr; grid-template-rows: 1fr; }
  .ix-wall.ix-n2 .ix-tile:first-child, .ix-wall.ix-n1 .ix-tile:first-child { grid-row: auto; }
  .ix-wall.ix-n3 { grid-template-columns: 2fr 1fr; }
  .ix-wall.ix-n4 .ix-tile:last-child { grid-column: span 2; }
  .ix-fotomuur .ix-cap { position: absolute; left: 6cqw; bottom: 5cqh; font-size: 2.6cqw; }
  .ix-fotomuur .ix-foot img { display: none; }

  /* Vandaag */
  .ix-vandaag .ix-body { position: absolute; left: 6cqw; right: 6cqw; top: 10cqh; }
  .ix-cards { display: flex; gap: 2cqw; margin-top: 6cqh; align-items: stretch; }
  .ix-card { flex: 0 1 30cqw; background: var(--card); color: var(--cardfg); border-radius: 1.8cqw; padding: 3cqh 2cqw; min-width: 0; }
  .ix-card h4 { margin: 0; font-size: 1.8cqw; font-weight: 500; color: var(--cardlab); }
  .ix-card .ix-big2 { font-family: var(--kop); font-weight: var(--kopw); font-size: 2.7cqw; line-height: 1.12; margin-top: 2cqh; overflow-wrap: break-word; hyphens: auto;
                     display: -webkit-box; -webkit-line-clamp: 3; -webkit-box-orient: vertical; overflow: hidden; }
  .ix-card .ix-sm { font-size: 1.8cqw; margin-top: 1cqh; opacity: .85; }
  .ix-card svg { width: 8cqw; height: 8cqw; margin-top: 1cqh; }
  .ix-card.ix-accent { background: var(--chip); color: var(--onchip); }
  .ix-card.ix-accent h4 { color: var(--onchip); }

  /* Live nieuws */
  .ix-livenieuws .ix-body { position: absolute; left: 6cqw; top: 11cqh; bottom: 15cqh; width: 46cqw; overflow: hidden; }
  .ix-livenieuws .ix-text { display: -webkit-box; -webkit-line-clamp: 4; -webkit-box-orient: vertical; overflow: hidden; }
  .ix-livenieuws .ix-title { font-size: 4.2cqw; line-height: 1.08; }
  .ix-livenieuws.ix-wide .ix-body { width: 80cqw; }
  .ix-livenieuws .ix-more { margin-top: 5cqh; border-top: .2cqw solid color-mix(in srgb, var(--gfg) 14%, transparent); padding-top: 2.4cqh; }
  .ix-livenieuws .ix-more div { font-size: 1.9cqw; margin-top: 1.2cqh; padding-left: 2cqw; position: relative; color: color-mix(in srgb, var(--gfg) 85%, transparent); }
  .ix-livenieuws .ix-more div::before { content: ""; position: absolute; left: 0; top: .5em; width: .8cqw; height: .8cqw; border-radius: 50%; background: var(--gbar); }
  .ix-livenieuws .ix-credit { position: absolute; left: 6cqw; top: 5cqh; font-size: 1.4cqw; opacity: .6; }
  .ix-counter { font-family: "Segoe UI", Arial, sans-serif; position: absolute; right: 2cqw; bottom: 2cqh; font-size: 1.4cqw; color: rgba(255,255,255,.75); background: rgba(6,39,46,.6); padding: .6cqh 1cqw; border-radius: 99px; z-index: 5; }

  /* Kalender */
  .ix-kalender .ix-body { position: absolute; left: 6cqw; top: 13cqh; width: 44cqw; }
  .ix-kalender .ix-week { font-family: var(--kop); font-weight: 800; font-size: 17cqw; line-height: .9; margin-top: 1cqh; font-variant-numeric: tabular-nums; }
  .ix-kalender .ix-day { font-size: 2.6cqw; margin-top: 3cqh; }
  .ix-kalender .ix-sm { font-size: 1.9cqw; color: color-mix(in srgb, var(--gfg) 70%, transparent); margin-top: 1cqh; }
  .ix-kalender .ix-pill2 { display: inline-block; margin-top: 4cqh; background: var(--chip); color: var(--onchip); font-weight: 600; font-size: 2cqw; padding: 1cqh 1.8cqw; border-radius: 99px; }
  .ix-month { position: absolute; right: 6cqw; top: 13cqh; width: 38cqw; background: var(--card); color: var(--cardfg); border-radius: 1.8cqw; padding: 3cqh 2cqw 2.6cqh; }
  .ix-month h4 { margin: 0 0 2cqh; font-size: 2.2cqw; font-weight: 600; }
  .ix-month .ix-grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: .6cqh .4cqw; text-align: center; font-size: 1.7cqw; font-variant-numeric: tabular-nums; }
  .ix-month .ix-grid .h { color: var(--cardlab); font-weight: 600; font-size: 1.4cqw; }
  .ix-month .ix-grid span { padding: .7cqh 0; border-radius: 99px; }
  .ix-month .ix-grid .we { color: color-mix(in srgb, var(--cardfg) 45%, transparent); }
  .ix-month .ix-grid .hol { color: var(--hl); font-weight: 600; }
  .ix-month .ix-grid .now { background: var(--hl); color: var(--onhl); font-weight: 700; }
  .ix-month .ix-next { margin-top: 2.4cqh; padding-top: 2cqh; border-top: .15cqw solid color-mix(in srgb, var(--cardfg) 14%, transparent); font-size: 1.7cqw; color: color-mix(in srgb, var(--cardfg) 85%, transparent); }

  /* Daglicht */
  .ix-daglicht .ix-body { position: absolute; left: 6cqw; top: 11cqh; right: 6cqw; }
  .ix-arc { position: absolute; left: 10cqw; right: 10cqw; top: 30cqh; height: 34cqh; }
  .ix-arc svg { width: 100%; height: 100%; overflow: visible; }
  .ix-sunfigs { position: absolute; left: 6cqw; right: 6cqw; bottom: 15cqh; display: flex; justify-content: space-between; }
  .ix-sunfigs div { text-align: center; min-width: 20cqw; }
  .ix-sunfigs b { display: block; font-family: var(--kop); font-size: 5cqw; line-height: 1; font-variant-numeric: tabular-nums; }
  .ix-sunfigs span { display: block; font-size: 1.8cqw; color: var(--glab); margin-top: 1cqh; }
  .ix-sunfigs .mid b { color: var(--gbar); }
  .ix-sunfigs .mid em { display: block; font-style: normal; font-size: 1.6cqw; color: color-mix(in srgb, var(--gfg) 75%, transparent); margin-top: .6cqh; }

  /* Feestdag */
  .ix-feestdag .ix-body { position: absolute; left: 6cqw; top: 50%; transform: translateY(-58%); width: 62cqw; }
  .ix-feestdag .ix-label { font-weight: 600; }
  .ix-feestdag .ix-big { font-size: 7.4cqw; line-height: 1.02; margin-top: 2.6cqh; }
  .ix-feestdag .ix-text { color: var(--gfg); font-size: 2.6cqw; }
  .ix-feestdag .ix-date { position: absolute; right: 8cqw; top: 50%; transform: translateY(-60%) rotate(-4deg); padding: 3cqh 3cqw; border-radius: 2cqw; min-width: 18cqw; }
  .ix-feestdag .ix-date b { font-size: 10cqw; }
  .ix-feestdag .ix-date span { font-size: 2.6cqw; }
  .ix-feestdag .ix-also { margin-top: 3cqh; font-size: 1.9cqw; }

  /* Weekend */
  .ix-weekend .ix-body { position: absolute; left: 6cqw; top: 14cqh; }
  .ix-weekend .ix-label { font-weight: 600; }
  .ix-weekend .ix-big { font-size: 9cqw; line-height: 1; margin-top: 2cqh; }
  .ix-weekend .ix-text { color: var(--gfg); font-size: 2.4cqw; margin-top: 3cqh; }
  .ix-wkdays { position: absolute; right: 6cqw; bottom: 16cqh; display: flex; gap: 1.6cqw; }
  .ix-wkdays > div { background: var(--card); color: var(--cardfg); border-radius: 1.8cqw; padding: 2.4cqh 2cqw; width: 17cqw; text-align: center; }
  .ix-wkdays h4 { margin: 0; font-size: 2cqw; font-weight: 600; color: var(--cardlab); }
  .ix-wkdays svg { width: 9cqw; height: 9cqw; margin: 1cqh auto 0; display: block; }
  .ix-wkdays b { font-family: var(--kop); font-size: 3.4cqw; }
  .ix-wkdays span { display: block; font-size: 1.5cqw; opacity: .8; margin-top: .4cqh; }

  /* Wist je dat */
  .ix-weetje .ix-body { position: absolute; left: 6cqw; top: 50%; transform: translateY(-58%); width: 80cqw; }
  .ix-weetje.ix-hasimg .ix-body { width: 44cqw; }
  .ix-weetje .ix-label { color: var(--gbar); font-weight: 600; font-size: 2.8cqw; }
  .ix-weetje .ix-big { font-size: 4.6cqw; line-height: 1.12; margin-top: 3cqh; }
  .ix-weetje.ix-hasimg .ix-big { font-size: 3.8cqw; }
  .ix-dots { display: flex; gap: .8cqw; margin-top: 4cqh; }
  .ix-dots i { width: 1cqw; height: 1cqw; border-radius: 50%; background: color-mix(in srgb, var(--gfg) 15%, transparent); }
  .ix-dots i.on { background: var(--glab); }

  /* Tekst */
  .ix-tekst .ix-body { position: absolute; left: 6cqw; top: 50%; transform: translateY(-58%); width: 80cqw; }
  .ix-tekst.ix-hasqr .ix-body { width: 62cqw; }
  .ix-tekst .ix-big { font-size: 6.4cqw; margin-top: 3cqh; line-height: 1.05; }
  .ix-tekst .ix-text { color: inherit; opacity: .9; }
  .ix-gb .ix-mark, .ix-gh .ix-mark { opacity: .16; }

  /* Webpagina (op de tv komt de echte pagina hier overheen in een eigen venster) */
  .ix-webpagina .ix-body { position: absolute; left: 6cqw; right: 6cqw; top: 50%; transform: translateY(-58%); }
  .ix-webpagina .ix-title { font-size: 5.6cqw; margin-top: 2.4cqh; line-height: 1.05; overflow-wrap: anywhere; }
  .ix-webpagina .ix-url { font-size: 2.4cqw; margin-top: 3cqh; opacity: .75; overflow-wrap: anywhere; }
  .ix-webpagina .ix-load { display: flex; gap: 1cqw; margin-top: 5cqh; }
  .ix-webpagina .ix-load i { width: 1.4cqw; height: 1.4cqw; border-radius: 50%; background: var(--gbar); animation: ixDot 1.2s ease-in-out infinite; }
  .ix-webpagina .ix-live { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; opacity: 0; transition: opacity .6s ease; z-index: 5; background: #fff; border: 0; pointer-events: none; }
  .ix-webpagina .ix-live.on { opacity: 1; }
  .ix-webpagina .ix-load i:nth-child(2) { animation-delay: .2s; } .ix-webpagina .ix-load i:nth-child(3) { animation-delay: .4s; }
  @keyframes ixDot { 0%, 100% { opacity: .25; transform: scale(.8); } 50% { opacity: 1; transform: none; } }
  /* ---------- Extra sjablonen om zelf in te vullen ---------- */
  .ix-head { position: absolute; left: 6cqw; right: 6cqw; top: 9cqh; }
  .ix-head .ix-title { font-size: 4.6cqw; margin-top: 2cqh; line-height: 1.05; }
  .ix-wide-body { position: absolute; left: 6cqw; right: 6cqw; top: 10cqh; }
  .ix-wide-body .ix-title { font-size: 4.8cqw; margin-top: 2.4cqh; line-height: 1.05; }

  /* Drie foto's */
  .ix-trio { position: absolute; left: 6cqw; right: 6cqw; top: 34cqh; bottom: 16cqh; display: grid; grid-template-columns: repeat(var(--n, 3), 1fr); gap: 2cqw; }
  .ix-drieluik.ix-nohead .ix-trio { top: 8cqh; }
  .ix-trio figure { margin: 0; display: flex; flex-direction: column; min-height: 0; }
  .ix-trio .ix-ph { flex: 1; border-radius: 1.4cqw; overflow: hidden; background: var(--card); position: relative; min-height: 0; }
  .ix-trio .ix-ph img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; }
  .ix-trio figcaption { font-size: 2cqw; margin-top: 1.6cqh; font-weight: 400; line-height: 1.25; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }

  /* Grote foto met tekst */
  .ix-uitgelicht .ix-full { position: absolute; inset: 0; overflow: hidden; background: var(--card); }
  .ix-uitgelicht .ix-full img { width: 100%; height: 100%; object-fit: cover; }
  .ix-uitgelicht .ix-full::after { content: ""; position: absolute; inset: 0;
    background: linear-gradient(0deg, color-mix(in srgb, var(--g) 94%, transparent) 0%, color-mix(in srgb, var(--g) 60%, transparent) 40%, transparent 72%); }
  .ix-uitgelicht .ix-body { position: absolute; left: 6cqw; right: 28cqw; bottom: 15cqh; }
  .ix-uitgelicht .ix-title { font-size: 5.6cqw; margin-top: 2cqh; line-height: 1.05; }
  .ix-uitgelicht .ix-text { margin-top: 2.6cqh; }

  /* Stappenplan */
  .ix-steps { display: grid; grid-template-columns: repeat(var(--n, 3), 1fr); gap: 2cqw; margin-top: 6cqh; }
  .ix-step { background: var(--card); color: var(--cardfg); border-radius: 1.6cqw; padding: 3.4cqh 2cqw; min-width: 0; }
  .ix-step .ix-n { display: flex; width: 5.4cqw; height: 5.4cqw; border-radius: 50%; background: var(--chip); color: var(--onchip); align-items: center; justify-content: center;
                   font-family: var(--kop); font-weight: var(--kopw); font-size: 2.6cqw; }
  .ix-step .ix-st { font-family: var(--kop); font-weight: var(--kopw); font-size: 2.5cqw; margin-top: 3cqh; line-height: 1.1; }
  .ix-step .ix-sd { font-size: 1.8cqw; margin-top: 1.6cqh; line-height: 1.35; color: color-mix(in srgb, var(--cardfg) 85%, transparent); }

  /* Vergelijken */
  .ix-cols { display: grid; grid-template-columns: 1fr 1fr; gap: 2.4cqw; margin-top: 5.5cqh; }
  .ix-col { background: var(--card); color: var(--cardfg); border-radius: 1.6cqw; padding: 3.4cqh 2.6cqw; min-width: 0; }
  .ix-col + .ix-col { background: var(--chip); color: var(--onchip); }
  .ix-col .ix-ch { font-family: var(--kop); font-weight: var(--kopw); font-size: 3cqw; line-height: 1.1; }
  .ix-col .ix-list { margin-top: 2cqh; }
  .ix-col .ix-list li { font-size: 2.1cqw; }
  .ix-col .ix-list li::before { background: var(--cardlab); }
  .ix-col + .ix-col .ix-list li::before { background: currentColor; }

  /* Nieuwe collega */
  .ix-collega .ix-body { position: absolute; left: 6cqw; top: 14cqh; width: 52cqw; }
  .ix-collega.ix-noimg .ix-body { width: 80cqw; }
  .ix-collega .ix-name { font-size: 6.4cqw; margin-top: 2.4cqh; line-height: 1.02; color: var(--gname); }
  .ix-collega .ix-role { font-size: 2.6cqw; margin-top: 2cqh; font-weight: 500; }
  .ix-collega .ix-bar { margin-top: 3.6cqh; }
  .ix-collega .ix-pic { position: absolute; right: 7cqw; top: 13cqh; width: 29cqw; aspect-ratio: 1; border-radius: 50%; overflow: hidden; background: var(--card);
                        box-shadow: 0 0 0 1cqw color-mix(in srgb, var(--gfg) 18%, transparent); }
  .ix-collega .ix-pic img { width: 100%; height: 100%; object-fit: cover; }

  /* Tijdlijn */
  .ix-line { position: relative; display: grid; grid-template-columns: repeat(var(--n, 4), 1fr); gap: 2.4cqw; margin-top: 9cqh; padding-top: 6cqh; }
  .ix-line::before { content: ""; position: absolute; left: 0; right: 0; top: 1.4cqh; height: .45cqh; border-radius: 1cqh; background: color-mix(in srgb, var(--gfg) 22%, transparent); }
  .ix-tp { position: relative; min-width: 0; }
  .ix-tp::before { content: ""; position: absolute; left: 0; top: -6.2cqh; width: 3.2cqh; height: 3.2cqh; border-radius: 50%; background: var(--gbar);
                   box-shadow: 0 0 0 .8cqh var(--g); }
  .ix-tp b { display: block; font-family: var(--kop); font-weight: var(--kopw); font-size: 4cqw; line-height: 1; color: var(--glab); }
  .ix-tp span { display: block; font-size: 2cqw; margin-top: 2cqh; line-height: 1.3; }

  /* Lijst */
  .ix-lijst .ix-list { columns: 2; column-gap: 5cqw; margin-top: 4cqh; }
  .ix-lijst .ix-list li { font-size: 2.5cqw; margin: 0 0 2.6cqh; break-inside: avoid; }
  .ix-lijst .ix-list.ix-one { columns: 1; }

  /* Quiz */
  .ix-quiz .ix-q { font-size: 4.8cqw; margin-top: 2.4cqh; line-height: 1.08; }
  .ix-opts { display: grid; grid-template-columns: repeat(var(--n, 3), 1fr); gap: 2cqw; margin-top: 6cqh; }
  .ix-opt { display: flex; align-items: center; gap: 1.6cqw; background: var(--card); color: var(--cardfg); border-radius: 1.6cqw; padding: 2.4cqh 1.8cqw;
            font-size: 2.2cqw; line-height: 1.2; transition: background .6s, color .6s, opacity .6s; min-width: 0; }
  .ix-opt i { flex: none; font-style: normal; display: flex; width: 4.4cqw; height: 4.4cqw; border-radius: 50%; align-items: center; justify-content: center;
              background: color-mix(in srgb, var(--cardfg) 14%, transparent); font-family: var(--kop); font-weight: var(--kopw); font-size: 2.2cqw; }
  .ix-quiz.ix-reveal .ix-opt { opacity: .45; }
  .ix-quiz.ix-reveal .ix-opt.ix-right { opacity: 1; background: var(--chip); color: var(--onchip); }
  .ix-ans { margin-top: 5cqh; font-size: 3cqw; opacity: 0; transform: translateY(2cqh); transition: opacity .8s, transform .8s; }
  .ix-ans b { font-family: var(--kop); font-weight: var(--kopw); color: var(--glab); }
  .ix-quiz.ix-reveal .ix-ans { opacity: 1; transform: none; }
  .ix-quiz .ix-wait { position: absolute; left: 6cqw; right: 6cqw; bottom: 13cqh; height: .5cqh; border-radius: 1cqh; background: color-mix(in srgb, var(--gfg) 12%, transparent); overflow: hidden; }
  .ix-quiz .ix-wait div { height: 100%; width: 100%; background: var(--gbar); transform: scaleX(0); transform-origin: left; }
  .ix-slide.on.ix-quiz .ix-wait div { animation: ixGrowLin var(--half, 8s) linear forwards; }
  .ix-quiz.ix-reveal .ix-wait { opacity: 0; transition: opacity .4s; }

  /* Programma */
  .ix-prog { margin-top: 4.5cqh; }
  .ix-pr { display: grid; grid-template-columns: 17cqw 1fr; gap: 2cqw; align-items: baseline; padding: 1.7cqh 0; border-top: .2cqh solid color-mix(in srgb, var(--gfg) 16%, transparent); }
  .ix-pr:last-child { border-bottom: .2cqh solid color-mix(in srgb, var(--gfg) 16%, transparent); }
  .ix-pr b { font-family: var(--kop); font-weight: var(--kopw); font-size: 2.6cqw; color: var(--glab); font-variant-numeric: tabular-nums; white-space: nowrap; }
  .ix-pr span { font-size: 2.4cqw; font-weight: 400; line-height: 1.2; }
  .ix-programma.ix-many .ix-pr { padding: 1.2cqh 0; }
  .ix-programma.ix-many .ix-pr b { font-size: 2.2cqw; }
  .ix-programma.ix-many .ix-pr span { font-size: 2.1cqw; }

  /* Logo's */
  .ix-lgrid { display: grid; grid-template-columns: repeat(var(--n, 4), 1fr); gap: 2cqw; margin-top: 6cqh; }
  .ix-lg { background: #fff; border-radius: 1.4cqw; aspect-ratio: 16 / 9; display: flex; align-items: center; justify-content: center; padding: 3cqh 2.4cqw;
           box-shadow: 0 0 0 .15cqw rgba(0,0,0,.08); }
  .ix-lg img { max-width: 100%; max-height: 100%; object-fit: contain; }
`;
  const st = document.createElement('style'); st.textContent = css; document.head.appendChild(st);

  // ---------- Hulpjes ----------
  function h(tag, cls, html) { const e = document.createElement(tag); if (cls) e.className = cls; if (html != null) e.innerHTML = html; return e; }
  function txt(tag, cls, text, d) { const e = h(tag, cls); e.textContent = text || ''; if (d != null) e.style.setProperty('--d', d); return e; }
  function img(src, cls) { const i = new Image(); i.src = src; if (cls) i.className = cls; i.alt = ''; return i; }
  function anim(e, d) { e.classList.add('ix-a'); e.style.setProperty('--d', d); return e; }
  IX.base = 'media/';
  IX.asset = '';   // waar logo's en fonts staan
  IX.file = name => IX.base + encodeURIComponent(name);
  IX.feedBase = 'media/fotofeed/';   // fotofeed: willekeurige foto's uit het fotoarchief

  // ---------- QR-code (byte-modus, foutcorrectie M, versie 1 t/m 10; tot ~210 tekens) ----------
  const QR = (function () {
    // [ec-codewoorden per blok, [aantal blokken, datacodewoorden per blok], ...] voor niveau M
    const BLOCKS = [null, [10, [1, 16]], [16, [1, 28]], [26, [1, 44]], [18, [2, 32]], [24, [2, 43]], [16, [4, 27]],
      [18, [4, 31]], [22, [2, 38], [2, 39]], [22, [3, 36], [2, 37]], [26, [4, 43], [1, 44]]];
    const ALIGN = [null, [], [6, 18], [6, 22], [6, 26], [6, 30], [6, 34], [6, 22, 38], [6, 24, 42], [6, 26, 46], [6, 28, 50]];
    function mul(x, y) { let z = 0; for (let i = 7; i >= 0; i--) { z = (z << 1) ^ ((z >>> 7) * 0x11D); z ^= ((y >>> i) & 1) * x; } return z; }
    function divisor(deg) {
      const r = new Array(deg).fill(0); r[deg - 1] = 1; let root = 1;
      for (let i = 0; i < deg; i++) { for (let j = 0; j < deg; j++) { r[j] = mul(r[j], root); if (j + 1 < deg) r[j] ^= r[j + 1]; } root = mul(root, 2); }
      return r;
    }
    function remainder(data, div) {
      const res = div.map(() => 0);
      for (const b of data) { const f = b ^ res.shift(); res.push(0); div.forEach((c, i) => { res[i] ^= mul(c, f); }); }
      return res;
    }
    function dataCap(v) { const b = BLOCKS[v]; let n = 0; for (let k = 1; k < b.length; k++) n += b[k][0] * b[k][1]; return n; }

    function encode(text) {
      const bytes = Array.from(new TextEncoder().encode(text));
      let v = 1;
      for (; v <= 10; v++) if (4 + (v < 10 ? 8 : 16) + bytes.length * 8 <= dataCap(v) * 8) break;
      if (v > 10) return null;
      const cap = dataCap(v);
      // bits
      const bits = [];
      const put = (val, len) => { for (let i = len - 1; i >= 0; i--) bits.push((val >>> i) & 1); };
      put(4, 4); put(bytes.length, v < 10 ? 8 : 16); bytes.forEach(b => put(b, 8));
      put(0, Math.min(4, cap * 8 - bits.length));
      while (bits.length % 8) bits.push(0);
      const data = [];
      for (let i = 0; i < bits.length; i += 8) data.push(parseInt(bits.slice(i, i + 8).join(''), 2));
      for (let p = 0xEC; data.length < cap; p ^= 0xEC ^ 0x11) data.push(p);
      // blokken + foutcorrectie, dan vervlechten
      const ecLen = BLOCKS[v][0], div = divisor(ecLen), blocks = [];
      let k = 0;
      for (let g = 1; g < BLOCKS[v].length; g++) for (let n = 0; n < BLOCKS[v][g][0]; n++) {
        const d = data.slice(k, k + BLOCKS[v][g][1]); k += d.length; blocks.push({ d, e: remainder(d, div) });
      }
      const out = [];
      const maxD = Math.max(...blocks.map(b => b.d.length));
      for (let i = 0; i < maxD; i++) blocks.forEach(b => { if (i < b.d.length) out.push(b.d[i]); });
      for (let i = 0; i < ecLen; i++) blocks.forEach(b => out.push(b.e[i]));
      return { v, words: out };
    }

    function matrix(text) {
      const enc = encode(text); if (!enc) return null;
      const v = enc.v, size = v * 4 + 17;
      const m = [], fn = [];
      for (let y = 0; y < size; y++) { m.push(new Array(size).fill(false)); fn.push(new Array(size).fill(false)); }
      const set = (x, y, dark) => { m[y][x] = dark; fn[y][x] = true; };
      // timing
      for (let i = 0; i < size; i++) { set(6, i, i % 2 === 0); set(i, 6, i % 2 === 0); }
      // finders met scheiding
      [[3, 3], [size - 4, 3], [3, size - 4]].forEach(([cx, cy]) => {
        for (let dy = -4; dy <= 4; dy++) for (let dx = -4; dx <= 4; dx++) {
          const x = cx + dx, y = cy + dy; if (x < 0 || y < 0 || x >= size || y >= size) continue;
          const d = Math.max(Math.abs(dx), Math.abs(dy)); set(x, y, d !== 2 && d !== 4);
        }
      });
      // uitlijning
      const al = ALIGN[v], na = al.length;
      for (let i = 0; i < na; i++) for (let j = 0; j < na; j++) {
        if ((i === 0 && j === 0) || (i === 0 && j === na - 1) || (i === na - 1 && j === 0)) continue;
        for (let dy = -2; dy <= 2; dy++) for (let dx = -2; dx <= 2; dx++) set(al[i] + dx, al[j] + dy, Math.max(Math.abs(dx), Math.abs(dy)) !== 1);
      }
      // gereserveerd voor formaat- en versie-informatie (later ingevuld)
      const drawFormat = mask => {
        const dat = (0 << 3) | mask; let rem = dat;
        for (let i = 0; i < 10; i++) rem = (rem << 1) ^ ((rem >>> 9) * 0x537);
        const b = ((dat << 10) | rem) ^ 0x5412, bit = i => ((b >>> i) & 1) === 1;
        for (let i = 0; i <= 5; i++) set(8, i, bit(i));
        set(8, 7, bit(6)); set(8, 8, bit(7)); set(7, 8, bit(8));
        for (let i = 9; i < 15; i++) set(14 - i, 8, bit(i));
        for (let i = 0; i < 8; i++) set(size - 1 - i, 8, bit(i));
        for (let i = 8; i < 15; i++) set(8, size - 15 + i, bit(i));
        set(8, size - 8, true);
      };
      drawFormat(0);
      if (v >= 7) {
        let rem = v; for (let i = 0; i < 12; i++) rem = (rem << 1) ^ ((rem >>> 11) * 0x1F25);
        const b = (v << 12) | rem;
        for (let i = 0; i < 18; i++) { const d = ((b >>> i) & 1) === 1, a = size - 11 + i % 3, c = Math.floor(i / 3); set(a, c, d); set(c, a, d); }
      }
      // gegevens zigzaggend plaatsen
      let i = 0; const w = enc.words;
      for (let right = size - 1; right >= 1; right -= 2) {
        if (right === 6) right = 5;
        for (let vert = 0; vert < size; vert++) for (let j = 0; j < 2; j++) {
          const x = right - j, up = ((right + 1) & 2) === 0, y = up ? size - 1 - vert : vert;
          if (!fn[y][x] && i < w.length * 8) { m[y][x] = ((w[i >>> 3] >>> (7 - (i & 7))) & 1) === 1; i++; }
        }
      }
      // beste masker kiezen
      const MASK = [(x, y) => (x + y) % 2 === 0, (x, y) => y % 2 === 0, (x, y) => x % 3 === 0, (x, y) => (x + y) % 3 === 0,
        (x, y) => (Math.floor(x / 3) + Math.floor(y / 2)) % 2 === 0, (x, y) => x * y % 2 + x * y % 3 === 0,
        (x, y) => (x * y % 2 + x * y % 3) % 2 === 0, (x, y) => ((x + y) % 2 + x * y % 3) % 2 === 0];
      const apply = k => { for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) if (!fn[y][x] && MASK[k](x, y)) m[y][x] = !m[y][x]; };
      const penalty = () => {
        let p = 0, dark = 0;
        const line = get => {
          let run = 1, prev = get(0);
          for (let t = 1; t < size; t++) { const c = get(t); if (c === prev) { run++; if (run === 5) p += 3; else if (run > 5) p++; } else { run = 1; prev = c; } }
          const s = []; for (let t = 0; t < size; t++) s.push(get(t) ? 1 : 0); const str = s.join('');
          p += 40 * ((str.match(/(?=10111010000)/g) || []).length + (str.match(/(?=00001011101)/g) || []).length);
        };
        for (let y = 0; y < size; y++) line(x => m[y][x]);
        for (let x = 0; x < size; x++) line(y => m[y][x]);
        for (let y = 0; y < size - 1; y++) for (let x = 0; x < size - 1; x++) { const c = m[y][x]; if (c === m[y][x + 1] && c === m[y + 1][x] && c === m[y + 1][x + 1]) p += 3; }
        for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) if (m[y][x]) dark++;
        return p + Math.floor(Math.abs(dark * 20 - size * size * 10) / (size * size)) * 10;
      };
      let best = 0, bestP = Infinity;
      for (let k = 0; k < 8; k++) { apply(k); drawFormat(k); const p = penalty(); if (p < bestP) { bestP = p; best = k; } apply(k); }
      apply(best); drawFormat(best);
      return m;
    }

    function svg(text, color) {
      const m = matrix(text); if (!m) return '';
      const n = m.length, q = 4, sz = n + q * 2; let d = '';
      for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) if (m[y][x]) d += 'M' + (x + q) + ' ' + (y + q) + 'h1v1h-1z';
      return '<svg viewBox="0 0 ' + sz + ' ' + sz + '" xmlns="http://www.w3.org/2000/svg" shape-rendering="crispEdges"><rect width="' + sz + '" height="' + sz + '" fill="#fff"/><path fill="' + (color || '#06272E') + '" d="' + d + '"/></svg>';
    }
    return { matrix, svg, _remainder: remainder, _divisor: divisor };
  })();
  IX.qr = QR;

  const MONTHS = ['jan', 'feb', 'mrt', 'apr', 'mei', 'jun', 'jul', 'aug', 'sep', 'okt', 'nov', 'dec'];
  function day0(d) { const x = new Date(d); x.setHours(0, 0, 0, 0); return x; }
  function parseDate(s) { return s ? new Date(s + 'T00:00') : null; }
  function dateBlock(iso) {
    const d = parseDate(iso); const b = h('div', 'ix-date');
    if (!d || isNaN(d)) return b;
    b.appendChild(txt('b', '', String(d.getDate()))); b.appendChild(txt('span', '', MONTHS[d.getMonth()])); return b;
  }
  // "Vandaag", "Morgen", "Over 5 dagen" (tot twee weken vooruit)
  function untilText(iso) {
    const d = parseDate(iso); if (!d) return '';
    const n = Math.round((d - day0(new Date())) / 864e5);
    return n === 0 ? 'Vandaag' : n === 1 ? 'Morgen' : n > 1 && n < 15 ? 'Over ' + n + ' dagen' : '';
  }
  function qrCard(link, label) {
    if (!link) return null;
    const svg = QR.svg(link); if (!svg) return null;
    const c = h('div', 'ix-qr', svg); c.appendChild(txt('span', '', label || 'Scan voor meer info')); return c;
  }
  function media(name, cls) {
    const wrap = h('div', cls);
    if (/\.(mp4|webm)$/i.test(name)) {
      const v = document.createElement('video'); v.src = IX.file(name); v.muted = true; v.loop = true; v.playsInline = true; v.autoplay = true;
      wrap.appendChild(v); setTimeout(() => v.play().catch(() => {}), 50);
    } else wrap.appendChild(img(IX.file(name), 'ix-kb'));
    return wrap;
  }
  // Getal laten optellen ("1.250+" telt op tot 1.250, voor- en achtervoegsels blijven staan)
  function countUp(el, text, d) {
    el.textContent = text || '';
    const m = /^(\D*?)(\d[\d.]*(?:,\d+)?)(.*)$/.exec(text || ''); if (!m) return;
    const raw = m[2], num = parseFloat(raw.replace(/\./g, '').replace(',', '.')); if (!isFinite(num)) return;
    const dec = raw.includes(',') ? raw.split(',')[1].length : 0;
    const fmt = v => m[1] + v.toLocaleString('nl-NL', { minimumFractionDigits: dec, maximumFractionDigits: dec, useGrouping: raw.includes('.') || num >= 10000 }) + m[3];
    el.textContent = fmt(0);
    const start = performance.now() + d * 140 + 600;
    const step = t => { if (!el.isConnected) return; const p = Math.min(1, Math.max(0, (t - start) / 1700)); el.textContent = fmt(num * (1 - Math.pow(1 - p, 3))); if (p < 1) requestAnimationFrame(step); };
    requestAnimationFrame(step);
  }

  // ---------- Weer (MET Norway, locationforecast compact) ----------
  const DAYS = ['zondag', 'maandag', 'dinsdag', 'woensdag', 'donderdag', 'vrijdag', 'zaterdag'];
  function describe(code) {
    const c = (code || '').replace(/_(day|night|polartwilight)$/, '');
    const night = /_night$/.test(code || '');
    if (c.includes('thunder')) return { t: 'Onweer', i: 'thunder' };
    if (c.includes('sleet')) return { t: 'Natte sneeuw', i: 'snow' };
    if (c.includes('snow')) return { t: 'Sneeuw', i: 'snow' };
    if (c.includes('rainshowers')) return { t: 'Regenbuien', i: 'showers' };
    if (c === 'lightrain') return { t: 'Lichte regen', i: 'rain' };
    if (c === 'heavyrain') return { t: 'Zware regen', i: 'rain' };
    if (c.includes('rain')) return { t: 'Regen', i: 'rain' };
    if (c === 'fog') return { t: 'Mist', i: 'fog' };
    if (c === 'cloudy') return { t: 'Bewolkt', i: 'cloud' };
    if (c === 'partlycloudy') return { t: 'Half bewolkt', i: night ? 'cloud' : 'partly' };
    if (c === 'fair') return { t: night ? 'Vrijwel helder' : 'Licht bewolkt', i: night ? 'moon' : 'partly' };
    if (c === 'clearsky') return { t: night ? 'Helder' : 'Zonnig', i: night ? 'moon' : 'sun' };
    return { t: '', i: 'cloud' };
  }
  IX.weather = function (W) {
    try {
      const ts = W.properties.timeseries; const now = Date.now();
      const cur = ts.find(t => new Date(t.time).getTime() >= now - 3600e3) || ts[0];
      const sym = c => (c.data.next_1_hours || c.data.next_6_hours || c.data.next_12_hours || { summary: {} }).summary.symbol_code;
      const d = cur.data.instant.details;
      const out = { temp: Math.round(d.air_temperature), wind: Math.round((d.wind_speed || 0) * 3.6), ...describe(sym(cur)), days: [] };
      const byDay = {};
      ts.forEach(t => { const dt = new Date(t.time); const k = dt.toDateString(); (byDay[k] = byDay[k] || []).push({ dt, t }); });
      const today = new Date().toDateString();
      Object.keys(byDay).filter(k => k !== today).slice(0, 3).forEach(k => {
        const list = byDay[k]; const temps = list.map(x => x.t.data.instant.details.air_temperature);
        const noon = list.reduce((a, b) => Math.abs(b.dt.getHours() - 13) < Math.abs(a.dt.getHours() - 13) ? b : a);
        const ds = describe(sym(noon.t));
        out.days.push({ name: DAYS[list[0].dt.getDay()], min: Math.round(Math.min(...temps)), max: Math.round(Math.max(...temps)), i: ds.i, t: ds.t });
      });
      return out;
    } catch (e) { return null; }
  };

  // Eenvoudige, gevulde weericonen (zon oranje, wolk wit, regen blauw)
  IX.icon = function (kind) {
    const sun = '<circle cx="32" cy="30" r="11" fill="#FE931F"/>' + [0, 45, 90, 135, 180, 225, 270, 315].map(a =>
      `<rect x="30.5" y="8" width="3" height="8" rx="1.5" fill="#FE931F" transform="rotate(${a} 32 30)"/>`).join('');
    const cloud = (x = 0, y = 0, c = '#fff') => `<path transform="translate(${x} ${y})" fill="${c}" d="M20 50h26a10 10 0 0 0 0-20 14 14 0 0 0-27-3 11 11 0 0 0 1 23z"/>`;
    const drops = '<path fill="#00AEC7" d="M24 54l-3 6a2 2 0 0 0 4 1l2-6zM34 54l-3 6a2 2 0 0 0 4 1l2-6zM44 54l-3 6a2 2 0 0 0 4 1l2-6z"/>';
    const map = {
      sun: sun,
      moon: '<path fill="#fff" d="M38 12a20 20 0 1 0 14 30A16 16 0 0 1 38 12z"/>',
      partly: '<g transform="translate(6 -6) scale(.8)">' + sun + '</g>' + cloud(2, 2),
      cloud: cloud(0, -4),
      rain: cloud(0, -8) + drops,
      showers: '<g transform="translate(8 -8) scale(.7)">' + sun + '</g>' + cloud(0, -8) + drops,
      snow: cloud(0, -8) + '<g fill="#fff"><circle cx="24" cy="57" r="2.6"/><circle cx="34" cy="60" r="2.6"/><circle cx="44" cy="57" r="2.6"/></g>',
      thunder: cloud(0, -8) + '<path fill="#FE931F" d="M34 44l-8 12h6l-3 10 10-14h-6l3-8z"/>',
      fog: '<g fill="#fff"><rect x="10" y="24" width="44" height="4" rx="2"/><rect x="14" y="33" width="36" height="4" rx="2" opacity=".8"/><rect x="10" y="42" width="44" height="4" rx="2" opacity=".6"/></g>'
    };
    return `<svg viewBox="0 0 64 64" xmlns="http://www.w3.org/2000/svg">${map[kind] || map.cloud}</svg>`;
  };

  // ---------- Balk onderin ----------
  function foot(light) {
    const f = h('div', 'ix-foot');
    f.appendChild(img(IX.asset + (light ? 'logo-kleur.png' : 'logo-wit.png'), 'ix-logo'));
    const now = h('div', 'ix-now');
    const w = IX.weather(window.WEATHER);
    const clock = h('span');
    const tick = () => { clock.textContent = new Date().toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }); };
    tick(); const iv = setInterval(() => { if (!f.isConnected) clearInterval(iv); else tick(); }, 5000);
    if (w) { now.insertAdjacentHTML('beforeend', IX.icon(w.i)); now.appendChild(txt('span', '', w.temp + '°')); }
    now.appendChild(clock);
    f.appendChild(now);
    return f;
  }

  // ---------- Sjablonen ----------
  // Elk sjabloon geeft { el, seconds } terug; seconds = null betekent: tot de video klaar is.
  const T = {};

  T.nieuws = function (s) {
    const el = h('div', 'ix-slide ix-nieuws' + (s.afbeelding ? '' : ' ix-noimg'));
    if (s.afbeelding) { const p = h('div', 'ix-photo'); p.appendChild(img(IX.file(s.afbeelding), 'ix-kb')); el.appendChild(p); }
    else el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Intern nieuws'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Titel van het nieuws'), 1));
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 3));
    el.appendChild(b);
    const q = qrCard(s.link, s.linkTekst); if (q) { el.appendChild(anim(q, 4)); if (!s.afbeelding) b.style.width = '58cqw'; }
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  T.referentie = function (s) {
    const el = h('div', 'ix-slide ix-referentie ix-light' + (s.afbeelding ? '' : ' ix-noimg'));
    if (s.afbeelding) {
      el.appendChild(anim(h('div', 'ix-ring'), 1));
      const c = h('div', 'ix-circle' + (s.logo ? ' ix-logo' : '')); c.appendChild(img(IX.file(s.afbeelding))); el.appendChild(anim(c, 0));
    }
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-quote-mark', '“'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-quote', s.quote || 'Hier komt de quote van de klant.'), 1));
    const who = h('div', 'ix-who');
    const n = h('b'); n.textContent = s.naam || ''; who.appendChild(n);
    if (s.functie) who.appendChild(document.createTextNode((s.naam ? ', ' : '') + s.functie));
    if (s.bedrijf) { who.appendChild(h('br')); const f = h('span', 'ix-firm'); f.textContent = s.bedrijf; who.appendChild(f); }
    b.appendChild(anim(who, 2));
    el.appendChild(b); el.appendChild(foot(true));
    return { el, seconds: s.seconden || 14 };
  };

  T.weer = function (s) {
    const el = h('div', 'ix-slide ix-weer');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const w = IX.weather(window.WEATHER);
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.titel || ('Het weer in ' + (window.WEATHER_PLACE || 'Sliedrecht'))), 0));
    if (!w) { b.appendChild(anim(txt('div', 'ix-kop ix-title', 'Weerbericht wordt opgehaald…'), 1)); }
    else {
      const cur = h('div', 'ix-cur');
      cur.insertAdjacentHTML('beforeend', IX.icon(w.i));
      cur.appendChild(txt('div', 'ix-kop ix-temp', w.temp + '°'));
      const dd = h('div'); dd.appendChild(txt('div', 'ix-desc', w.t)); dd.appendChild(txt('div', 'ix-wind', 'Wind ' + w.wind + ' km/u')); cur.appendChild(dd);
      b.appendChild(anim(cur, 1));
      const days = h('div', 'ix-days');
      w.days.forEach((d, i) => {
        const c = h('div', 'ix-day'); c.insertAdjacentHTML('beforeend', IX.icon(d.i));
        const t = h('div'); t.appendChild(txt('div', 'ix-dn', d.name.charAt(0).toUpperCase() + d.name.slice(1)));
        t.appendChild(h('div', 'ix-mm', d.max + '° <span>/ ' + d.min + '°</span>')); c.appendChild(t);
        days.appendChild(anim(c, 2 + i));
      });
      b.appendChild(days);
    }
    el.appendChild(b);
    el.appendChild(txt('div', 'ix-credit', 'Weerdata: MET Norway'));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  T.media = function (s) {
    const name = s.bestand || '';
    const src = s.src || IX.file(name);
    const el = h('div', 'ix-slide ix-media' + (s.passend === 'vullen' ? ' ix-cover' : ''));
    if (/\.(mp4|webm)(\?|$)/i.test(src)) {
      const v = document.createElement('video'); v.src = src; v.muted = !window.SOUND; v.playsInline = true; v.preload = 'auto';
      el.appendChild(v);
      return { el, seconds: null, video: v };
    }
    el.appendChild(img(src));
    return { el, seconds: s.seconden || 10 };
  };

  T.welkom = function (s) {
    const el = h('div', 'ix-slide ix-welkom' + (s.logo ? ' ix-haslogo' : ''));
    if (s.foto) { const bg = h('div', 'ix-bg'); bg.appendChild(img(IX.file(s.foto), 'ix-kb')); el.appendChild(bg); }
    else el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    el.appendChild(img(IX.asset + 'logo-wit.png', 'ix-toplogo ix-logo'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-hi', s.kop || 'Welkom,'), 0));
    const n = anim(txt('div', 'ix-kop ix-name', s.naam || 'Naam van de bezoeker'), 1); b.appendChild(n);
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    b.appendChild(anim(txt('div', 'ix-sub', s.tekst || 'Fijn dat je er bent!'), 3));
    el.appendChild(b);
    if (s.logo) { const l = h('div', 'ix-guestlogo'); l.appendChild(img(IX.file(s.logo))); el.appendChild(anim(l, 2)); }
    return { el, seconds: s.seconden || 12, fit: n };
  };

  // ---------- Vergaderruimte ----------
  // Afspraken uit de dia zelf (met datum en tijd) en uit een agenda-link (window.MEETINGS, gevuld door het programma).
  // Een regel zonder datum is uiterlijk: komt de naam voor in de titel van een afspraak, dan krijgt die afspraak dat icoon en die achtergrond.
  IX.icsKey = u => { u = (u || '').trim(); if (/^webcal:\/\//i.test(u)) u = 'https://' + u.slice(9); return /^https?:\/\//i.test(u) ? u : ''; };
  IX.meetingsToday = function (s, now) {
    now = now || new Date();
    const day = d => d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
    const today = day(now), rows = (s.afspraken || []).filter(a => a && (a.naam || a.icoon || a.achtergrond));
    const rules = rows.filter(a => !a.datum && a.naam);
    const list = [];
    rows.filter(a => a.datum && a.van).forEach(a => {
      const van = new Date(a.datum + 'T' + a.van);
      let tot = a.tot ? new Date(a.datum + 'T' + a.tot) : new Date(+van + 36e5);
      if (!(tot > van)) tot = new Date(+van + 36e5);
      list.push({ titel: a.naam || 'Vergadering', wie: a.wie || '', van, tot, icoon: a.icoon || '', achtergrond: a.achtergrond || '' });
    });
    const key = IX.icsKey(s.ics), src = key ? ((window.MEETINGS || {})[key] || []) : [];
    src.filter(e => !e.heleDag).forEach(e => {
      const m = { titel: e.titel || 'Bezet', wie: '', van: new Date(e.van), tot: new Date(e.tot), icoon: '', achtergrond: '' };
      const r = rules.find(x => m.titel.toLowerCase().includes(x.naam.trim().toLowerCase()));
      if (r) { m.icoon = r.icoon || ''; m.achtergrond = r.achtergrond || ''; m.wie = r.wie || ''; }
      list.push(m);
    });
    return list.filter(m => day(m.van) === today && m.tot > now).sort((a, b) => a.van - b.van);
  };
  const hhmm = d => String(d.getHours()).padStart(2, '0') + '.' + String(d.getMinutes()).padStart(2, '0');
  T.vergadering = function (s) {
    // Op de tv: de nieuwste afspraken voor de volgende keer inladen
    if (!IX.editing && location.protocol === 'file:' && IX.icsKey(s.ics)) {
      const sc = document.createElement('script'); sc.src = 'vergaderingen.js?' + Date.now();
      sc.onload = sc.onerror = () => sc.remove(); document.head.appendChild(sc);
    }
    const now = new Date(), list = IX.meetingsToday(s, now), vooraf = (+s.vooraf || 30) * 6e4;
    let cur = list.find(m => m.van <= now), mode = cur ? 'nu' : '';
    if (!cur && list.length && list[0].van - now <= vooraf) { cur = list[0]; mode = 'straks'; }
    if (!list.length && !IX.editing && s.leeg !== 'vrij') return null;
    if (!cur && IX.editing && !list.length) { cur = { titel: 'Naam van de vergadering', wie: 'Wie er komt (optioneel)', van: new Date(+now + 9e5), tot: new Date(+now + 45e5), icoon: s.icoon, achtergrond: s.achtergrond }; mode = 'straks'; }
    const icon = cur ? (cur.icoon || s.icoon) : '', bgf = cur ? (cur.achtergrond || s.achtergrond) : s.achtergrond;
    const el = h('div', 'ix-slide ix-welkom ix-vergadering' + (icon ? ' ix-haslogo' : '') + (cur ? '' : ' ix-vrij'));
    if (bgf) { const bg = h('div', 'ix-bg'); bg.appendChild(img(IX.file(bgf), 'ix-kb')); el.appendChild(bg); }
    else el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    el.appendChild(img(IX.asset + 'logo-wit.png', 'ix-toplogo ix-logo'));
    const room = (s.ruimte || '').trim(), b = h('div', 'ix-body');
    const lab = h('div', 'ix-kop ix-hi'); lab.appendChild(h('i'));
    lab.appendChild(document.createTextNode([room, !cur ? 'Vrij' : mode === 'nu' ? 'Nu bezig' : 'Straks, om ' + hhmm(cur.van) + ' uur'].filter(Boolean).join('  ·  ')));
    b.appendChild(anim(lab, 0));
    let fit;
    if (cur) {
      fit = anim(txt('div', 'ix-kop ix-name', cur.titel), 1); b.appendChild(fit);
      const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
      b.appendChild(anim(txt('div', 'ix-sub', [hhmm(cur.van) + ' – ' + hhmm(cur.tot) + ' uur', cur.wie].filter(Boolean).join('  ·  ')), 3));
    } else {
      fit = anim(txt('div', 'ix-kop ix-name', s.vrijTekst || 'Deze ruimte is vrij'), 1); b.appendChild(fit);
      const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
      b.appendChild(anim(txt('div', 'ix-sub', list.length ? 'Tot ' + hhmm(list[0].van) + ' uur' : 'De rest van de dag'), 3));
    }
    el.appendChild(b);
    if (icon) { const l = h('div', 'ix-guestlogo'); l.appendChild(img(IX.file(icon))); el.appendChild(anim(l, 2)); }
    const later = list.filter(m => m !== cur).slice(0, 3);
    if (later.length) {
      const n = h('div', 'ix-next');
      later.forEach((m, i) => { const d = h('div'); d.appendChild(txt('b', '', i === 0 && cur ? 'Daarna, ' + hhmm(m.van) : hhmm(m.van) + ' – ' + hhmm(m.tot))); d.appendChild(txt('span', '', m.titel)); n.appendChild(d); });
      el.appendChild(anim(n, 4));
    }
    return { el, seconds: s.seconden || 15, fit };
  };

  T.evenement = function (s) {
    const side = !!s.afbeelding;
    const el = h('div', 'ix-slide ix-evenement' + (side ? '' : ' ix-wide'));
    if (side) el.appendChild(media(s.afbeelding, 'ix-side'));
    else el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    const w = h('div', 'ix-when'); w.appendChild(dateBlock(s.datum));
    const u = untilText(s.datum); if (u) w.appendChild(txt('div', 'ix-pill', u));
    if (s.datum) b.appendChild(anim(w, 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Naam van het evenement'), 1));
    const meta = [s.tijd, s.locatie].filter(Boolean).join('  ·  ');
    if (meta) b.appendChild(anim(txt('div', 'ix-meta', meta), 2));
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 3));
    el.appendChild(b);
    const q = qrCard(s.link, s.linkTekst || 'Scan om je aan te melden'); if (q) el.appendChild(anim(q, 4));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.verjaardag = function (s) {
    const el = h('div', 'ix-slide ix-verjaardag' + (s.afbeelding ? '' : ' ix-noimg'));
    const conf = h('div', 'ix-confetti'), colors = ['var(--hl)', 'var(--paper)', 'var(--dark)', 'var(--mid)'];
    for (let i = 0; i < 26; i++) {
      const c = h('i'); c.style.left = (Math.random() * 100) + '%'; c.style.background = colors[i % 4];
      c.style.animationDuration = (5 + Math.random() * 5) + 's'; c.style.animationDelay = (-Math.random() * 8) + 's'; conf.appendChild(c);
    }
    el.appendChild(conf);
    if (s.afbeelding) { const p = h('div', 'ix-portrait'); p.appendChild(img(IX.file(s.afbeelding))); el.appendChild(anim(p, 1)); }
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Vandaag jarig'), 0));
    const n = anim(txt('div', 'ix-kop ix-name', s.naam || 'Naam'), 1); b.appendChild(n);
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    b.appendChild(anim(txt('div', 'ix-text', s.tekst || 'Gefeliciteerd namens iedereen bij Intermix.'), 3));
    el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12, fit: n };
  };

  T.vacature = function (s) {
    const side = !!s.afbeelding;
    const el = h('div', 'ix-slide ix-vacature ix-light' + (side ? '' : ' ix-wide'));
    if (side) el.appendChild(media(s.afbeelding, 'ix-side'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Wij zoeken'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Naam van de functie'), 1));
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    const lines = (s.tekst || '').split('\n').map(x => x.replace(/^[-•*]\s*/, '').trim()).filter(Boolean).slice(0, 5);
    if (lines.length) { const ul = h('ul', 'ix-list'); lines.forEach((l, i) => ul.appendChild(anim(txt('li', '', l), 3 + i))); b.appendChild(ul); }
    el.appendChild(b);
    const q = qrCard(s.link, s.linkTekst || 'Scan om te solliciteren'); if (q) el.appendChild(anim(q, 4));
    el.appendChild(foot(true));
    return { el, seconds: s.seconden || 14 };
  };

  T.cijfers = function (s) {
    const el = h('div', 'ix-slide ix-cijfers');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'In cijfers'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Intermix in cijfers'), 1));
    const figs = h('div', 'ix-figs');
    // Lange getallen (zoals 500.000+) kleiner, zodat ze in hun kolom passen; alle drie even groot
    const longest = Math.max(1, ...[1, 2, 3].map(i => String(s['getal' + i] || '').length));
    const cols = Math.max(1, [1, 2, 3].filter(i => s['getal' + i]).length);
    figs.style.setProperty('--figsize', Math.min(8.4, (82 / cols - 6) / (0.5 * longest)).toFixed(2) + 'cqw');
    [1, 2, 3].forEach(i => {
      const g = s['getal' + i], l = s['tekst' + i]; if (!g) return;
      const f = h('div', 'ix-fig'); const big = h('b'); countUp(big, g, 2 + i); f.appendChild(big); f.appendChild(txt('span', '', l || ''));
      figs.appendChild(anim(f, 2 + i));
    });
    b.appendChild(figs); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  // Agenda: vult zichzelf met de komende evenementen. Niets gepland? Dan slaat de tv hem over.
  T.agenda = function (s) {
    const today = day0(new Date());
    const items = (IX.all || []).filter(e => e.type === 'evenement' && e.datum && parseDate(e.datum) >= today && IX.visible(e))
      .sort((a, b) => a.datum < b.datum ? -1 : a.datum > b.datum ? 1 : 0).slice(0, 4);
    if (!items.length && !IX.editing) return null;
    const el = h('div', 'ix-slide ix-agenda');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Agenda'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Binnenkort bij Intermix'), 1));
    const rows = h('div', 'ix-rows');
    if (!items.length) rows.appendChild(anim(txt('div', 'ix-meta', 'Nog geen evenementen met een datum. Voeg een dia Evenement toe.'), 2));
    items.forEach((e, i) => {
      const r = h('div', 'ix-row'); r.appendChild(dateBlock(e.datum));
      const t = h('div'); t.appendChild(txt('div', 'ix-rt', e.titel || 'Evenement'));
      const meta = [e.tijd, e.locatie].filter(Boolean).join('  ·  '); if (meta) t.appendChild(txt('div', 'ix-rm', meta));
      r.appendChild(t); const u = untilText(e.datum); if (u) r.appendChild(txt('div', 'ix-pill', u));
      rows.appendChild(anim(r, 2 + i));
    });
    b.appendChild(rows); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.tekst = function (s) {
    const kleur = s.kleur || 'petrol', light = kleur === 'wit';
    const q = qrCard(s.link, s.linkTekst);
    const el = h('div', 'ix-slide ix-tekst ix-' + kleur + (light ? ' ix-light' : '') + (q ? ' ix-hasqr' : ''));
    el.appendChild(img(IX.asset + (light ? 'icoon.png' : 'icoon-wit.png'), 'ix-mark'));
    const b = h('div', 'ix-body');
    if (s.label) b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-big', s.titel || 'Een korte, krachtige boodschap'), 1));
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 3));
    el.appendChild(b);
    if (q) el.appendChild(anim(q, 4));
    el.appendChild(foot(light));
    return { el, seconds: s.seconden || 12 };
  };

  T.aftellen = function (s) {
    const el = h('div', 'ix-slide ix-aftellen');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Nog even geduld'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || 'Waar tellen we naar af?'), 1));
    const target = s.datum ? new Date(s.datum + 'T' + (s.tijd || '00:00')) : null;
    const box = h('div', 'ix-count'), parts = ['dagen', 'uren', 'minuten', 'seconden'].map((n, i) => {
      const d = h('div'); const v = h('b'); d.appendChild(v); d.appendChild(txt('span', '', n)); box.appendChild(anim(d, 2 + i)); return v;
    });
    const done = txt('div', 'ix-kop ix-done', s.klaar || 'Het is zover');
    const tick = () => {
      if (!target || isNaN(target)) { parts.forEach(p => p.textContent = '–'); return; }
      let ms = target - new Date();
      if (ms <= 0) { if (box.isConnected) { box.replaceWith(done); done.classList.add('ix-a'); } return; }
      const d = Math.floor(ms / 864e5); ms -= d * 864e5; const hh = Math.floor(ms / 36e5); ms -= hh * 36e5; const mm = Math.floor(ms / 6e4); const ss = Math.floor((ms - mm * 6e4) / 1000);
      [d, hh, mm, ss].forEach((v, i) => parts[i].textContent = i === 0 ? v : String(v).padStart(2, '0'));
    };
    b.appendChild(box); tick();
    let started = false;
    const iv = setInterval(() => { if (started && !el.isConnected) return clearInterval(iv); started = true; tick(); }, 1000);
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 6));
    el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  T.klok = function (s) {
    const el = h('div', 'ix-slide ix-klok');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    const hr = new Date().getHours();
    b.appendChild(anim(txt('div', 'ix-kop ix-greet', s.titel || (hr < 12 ? 'Goedemorgen' : hr < 18 ? 'Goedemiddag' : 'Goedenavond')), 0));
    const t = anim(h('div', 'ix-time'), 1), day = anim(txt('div', 'ix-day', ''), 2), bar = h('div', 'ix-secs'), fill = h('div');
    bar.appendChild(fill); b.append(t, day, anim(bar, 3));
    const tick = () => {
      const n = new Date();
      t.innerHTML = String(n.getHours()).padStart(2, '0') + '<i>:</i>' + String(n.getMinutes()).padStart(2, '0');
      const d = n.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long' }); day.textContent = d.charAt(0).toUpperCase() + d.slice(1);
      fill.style.width = (n.getSeconds() / 59 * 100) + '%';
    };
    tick(); let started = false;
    const iv = setInterval(() => { if (started && !el.isConnected) return clearInterval(iv); started = true; tick(); }, 1000);
    el.appendChild(b);
    const w = IX.weather(window.WEATHER);
    if (w) { const x = h('div', 'ix-wx'); x.insertAdjacentHTML('beforeend', IX.icon(w.i)); x.appendChild(txt('b', '', w.temp + '°')); x.appendChild(txt('span', '', w.t)); el.appendChild(anim(x, 2)); }
    const f = foot(false); f.querySelector('.ix-now').style.visibility = 'hidden'; el.appendChild(f);
    return { el, seconds: s.seconden || 10 };
  };

  T.fotomuur = function (s) {
    // bron 'archief' = elke ronde andere foto's uit de fotofeed, anders de zelf gekozen foto's
    const archief = s.bron === 'archief';
    const pool = archief ? (window.PHOTOS || []).slice() : (s.afbeeldingen || []).filter(Boolean);
    if (archief && !pool.length && !IX.editing) return null;
    const src = n => archief ? IX.feedBase + encodeURIComponent(n) : IX.file(n);
    const el = h('div', 'ix-slide ix-fotomuur');
    const n = Math.min(5, pool.length) || 1;
    const wall = h('div', 'ix-wall ix-n' + n);
    const order = pool.slice().sort(() => Math.random() - .5);
    const tiles = [];
    for (let i = 0; i < Math.max(1, Math.min(5, pool.length)); i++) {
      const t = h('div', 'ix-tile');
      if (order[i]) t.appendChild(img(src(order[i]), 'ix-kb'));
      tiles.push(t); wall.appendChild(anim(t, i));
    }
    el.appendChild(wall);
    // af en toe een tegel wisselen naar een volgende foto
    if (pool.length > tiles.length) {
      let next = tiles.length, started = false;
      const iv = setInterval(() => {
        if (started && !el.isConnected) return clearInterval(iv); started = true;
        const t = tiles[Math.floor(Math.random() * tiles.length)], nu = img(src(order[next++ % order.length]), 'ix-kb');
        nu.style.opacity = 0; t.appendChild(nu); requestAnimationFrame(() => requestAnimationFrame(() => nu.style.opacity = 1));
        setTimeout(() => { while (t.children.length > 1) t.removeChild(t.firstChild); }, 1500);
      }, 3200);
    }
    if (s.titel) el.appendChild(anim(txt('div', 'ix-kop ix-cap', s.titel), 3));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 16 };
  };

  T.vandaag = function (s) {
    const now = new Date(), today = day0(now);
    const all = (IX.all || []).filter(x => IX.visible(x));
    const jarig = all.filter(x => x.type === 'verjaardag').map(x => x.naam).filter(Boolean);
    const events = all.filter(x => x.type === 'evenement' && x.datum && +parseDate(x.datum) === +today);
    const bezoek = all.filter(x => x.type === 'welkom').map(x => x.naam).filter(Boolean);
    if (window.VISITOR) bezoek.unshift(window.VISITOR);
    const el = h('div', 'ix-slide ix-vandaag');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Vandaag bij Intermix'), 0));
    const d = now.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long' });
    b.appendChild(anim(txt('div', 'ix-kop ix-title', d.charAt(0).toUpperCase() + d.slice(1)), 1));
    const cards = h('div', 'ix-cards'); let k = 2;
    const card = (title, big, small, accent) => { const c = h('div', 'ix-card' + (accent ? ' ix-accent' : '')); c.appendChild(txt('h4', '', title)); c.appendChild(txt('div', 'ix-big2', big)); if (small) c.appendChild(txt('div', 'ix-sm', small)); cards.appendChild(anim(c, k++)); return c; };
    if (jarig.length) card('Jarig', jarig.join(', '), 'Van harte gefeliciteerd', true);
    events.slice(0, 2).forEach(e => card('Vandaag', e.titel || 'Evenement', [e.tijd, e.locatie].filter(Boolean).join(' · ')));
    if (bezoek.length) card('Op bezoek', bezoek.slice(0, 2).join(', '), 'Welkom bij Intermix');
    const w = IX.weather(window.WEATHER);
    if (w) { const c = card('Het weer', w.temp + '°', w.t); c.insertBefore(h('div', '', IX.icon(w.i)), c.children[1]); }
    if (!cards.children.length) card('Vandaag', 'Een mooie dag', 'Fijne werkdag');
    b.appendChild(cards); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  // Live nieuws: koppen van de NOS, opgehaald door de tv zelf. Geen nieuws binnen? Dan overslaan.
  const newsAt = {};
  T.livenieuws = function (s) {
    const key = s.feed || 'algemeen', F = window.NEWS_FEEDS && window.NEWS_FEEDS[key];
    const news = F ? F.items : (key === 'algemeen' ? window.NEWS || [] : []);
    const source = F ? F.naam : (window.NEWS_SOURCE || 'NOS');
    if (!news.length) {
      if (!IX.editing) return null;
      const el = h('div', 'ix-slide ix-livenieuws ix-wide'); const b = h('div', 'ix-body');
      b.appendChild(txt('div', 'ix-kop ix-label', s.label || 'Het nieuws'));
      b.appendChild(txt('div', 'ix-kop ix-title', 'Het nieuws wordt opgehaald zodra deze pc online is.'));
      el.appendChild(b); el.appendChild(foot(false)); return { el, seconds: 8 };
    }
    const at = newsAt[key] = (newsAt[key] || 0) + 1;
    const top = news[(at - 1) % news.length];
    const el = h('div', 'ix-slide ix-livenieuws' + (top.foto ? '' : ' ix-wide'));
    if (top.foto) { const p = h('div', 'ix-side'); p.appendChild(img(top.foto, 'ix-kb')); el.appendChild(p); }
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Het nieuws'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', top.titel), 1));
    if (top.tekst) b.appendChild(anim(txt('div', 'ix-text', top.tekst.length > 160 ? top.tekst.slice(0, 157).trim() + '…' : top.tekst), 2));
    const more = h('div', 'ix-more');
    for (let i = 1; i <= 2; i++) { const o = news[(at - 1 + i) % news.length]; if (o && o !== top) more.appendChild(txt('div', '', o.titel)); }
    if (more.children.length) b.appendChild(anim(more, 3));
    el.appendChild(b);
    el.appendChild(txt('div', 'ix-credit', 'Bron: ' + source));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  // ---------- Algemene dia's ----------
  // Nederlandse feest- en bijzondere dagen voor een jaar: [datum, naam, korte regel]
  function easter(y) {
    const a = y % 19, b = Math.floor(y / 100), c = y % 100, d = Math.floor(b / 4), e = b % 4, f = Math.floor((b + 8) / 25), g = Math.floor((b - f + 1) / 3),
          hh = (19 * a + b - d - g + 15) % 30, i = Math.floor(c / 4), k = c % 4, l = (32 + 2 * e + 2 * i - hh - k) % 7, m = Math.floor((a + 11 * hh + 22 * l) / 451),
          mo = Math.floor((hh + l - 7 * m + 114) / 31), da = ((hh + l - 7 * m + 114) % 31) + 1;
    return new Date(y, mo - 1, da);
  }
  const addD = (d, n) => { const x = new Date(d); x.setDate(x.getDate() + n); return x; };
  const nthSunday = (y, mo, n) => { const d = new Date(y, mo, 1); d.setDate(1 + (7 - d.getDay()) % 7 + 7 * (n - 1)); return d; };
  const lastSunday = (y, mo) => { const d = new Date(y, mo + 1, 0); d.setDate(d.getDate() - d.getDay()); return d; };
  IX.holidays = function (y) {
    const e = easter(y), kd = new Date(y, 3, 27); if (kd.getDay() === 0) kd.setDate(26);
    const pd = new Date(y, 8, 1); pd.setDate(1 + (9 - pd.getDay()) % 7 + 14); // derde dinsdag van september
    return [
      [new Date(y, 0, 1), 'Nieuwjaarsdag', 'Gelukkig nieuwjaar!'],
      [new Date(y, 1, 14), 'Valentijnsdag', ''],
      [lastSunday(y, 2), 'Zomertijd', 'De klok gaat vannacht een uur vooruit.'],
      [addD(e, -2), 'Goede Vrijdag', ''],
      [e, 'Eerste Paasdag', 'Fijne Pasen!'], [addD(e, 1), 'Tweede Paasdag', 'Fijne Pasen!'],
      [kd, 'Koningsdag', 'Fijne Koningsdag!'],
      [new Date(y, 4, 4), 'Dodenherdenking', 'Om 20.00 uur is het twee minuten stil.'],
      [new Date(y, 4, 5), 'Bevrijdingsdag', ''],
      [nthSunday(y, 4, 2), 'Moederdag', ''],
      [addD(e, 39), 'Hemelvaartsdag', ''],
      [addD(e, 49), 'Eerste Pinksterdag', 'Fijne Pinksteren!'], [addD(e, 50), 'Tweede Pinksterdag', 'Fijne Pinksteren!'],
      [nthSunday(y, 5, 3), 'Vaderdag', ''],
      [pd, 'Prinsjesdag', ''],
      [new Date(y, 9, 4), 'Dierendag', ''],
      [lastSunday(y, 9), 'Wintertijd', 'De klok gaat vannacht een uur terug.'],
      [new Date(y, 11, 5), 'Pakjesavond', 'Fijne Sinterklaasavond!'],
      [new Date(y, 11, 25), 'Eerste Kerstdag', 'Fijne feestdagen!'], [new Date(y, 11, 26), 'Tweede Kerstdag', 'Fijne feestdagen!'],
      [new Date(y, 11, 31), 'Oudejaarsdag', 'Een fijne jaarwisseling!']
    ].map(x => ({ d: x[0], naam: x[1], regel: x[2] }));
  };
  const iso = d => d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
  // Komende feestdagen vanaf vandaag, binnen n dagen
  IX.nextHolidays = function (n, from) {
    const t = day0(from || new Date());
    return IX.holidays(t.getFullYear()).concat(IX.holidays(t.getFullYear() + 1))
      .filter(x => x.d >= t && (x.d - t) / 864e5 <= n).sort((a, b) => a.d - b.d);
  };
  function isoWeek(d) {
    const x = new Date(Date.UTC(d.getFullYear(), d.getMonth(), d.getDate())); const dn = x.getUTCDay() || 7;
    x.setUTCDate(x.getUTCDate() + 4 - dn); const y0 = new Date(Date.UTC(x.getUTCFullYear(), 0, 1));
    return Math.ceil(((x - y0) / 864e5 + 1) / 7);
  }
  const cap = t => t.charAt(0).toUpperCase() + t.slice(1);
  const longDate = d => cap(d.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long' }));

  T.kalender = function (s) {
    const now = new Date(), y = now.getFullYear();
    const el = h('div', 'ix-slide ix-kalender');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Het is week'), 0));
    b.appendChild(anim(txt('div', 'ix-week', String(isoWeek(now))), 1));
    b.appendChild(anim(txt('div', 'ix-day', longDate(now)), 2));
    const doy = Math.round((day0(now) - new Date(y, 0, 1)) / 864e5) + 1, len = (y % 4 === 0 && y % 100 !== 0) || y % 400 === 0 ? 366 : 365;
    b.appendChild(anim(txt('div', 'ix-sm', 'Dag ' + doy + ' van ' + len), 3));
    const wd = now.getDay();
    b.appendChild(anim(txt('div', 'ix-pill2', wd === 0 || wd === 6 ? 'Het is weekend' : wd === 5 ? 'Vandaag begint het weekend' : 'Nog ' + (5 - wd) + (5 - wd === 1 ? ' dag' : ' dagen') + ' tot het weekend'), 4));
    el.appendChild(b);
    // maandoverzicht
    const m = h('div', 'ix-month');
    m.appendChild(txt('h4', '', cap(now.toLocaleDateString('nl-NL', { month: 'long', year: 'numeric' }))));
    const g = h('div', 'ix-grid');
    ['ma', 'di', 'wo', 'do', 'vr', 'za', 'zo'].forEach(x => g.appendChild(txt('span', 'h', x)));
    const first = new Date(y, now.getMonth(), 1), days = new Date(y, now.getMonth() + 1, 0).getDate();
    const hol = IX.holidays(y).filter(x => x.d.getMonth() === now.getMonth()).map(x => x.d.getDate());
    for (let i = 0; i < ((first.getDay() + 6) % 7); i++) g.appendChild(h('span'));
    for (let d = 1; d <= days; d++) {
      const dw = new Date(y, now.getMonth(), d).getDay();
      g.appendChild(txt('span', d === now.getDate() ? 'now' : hol.includes(d) ? 'hol' : dw === 0 || dw === 6 ? 'we' : '', String(d)));
    }
    m.appendChild(g);
    const nx = IX.nextHolidays(400).find(x => +x.d > +day0(now));
    if (nx) { const n = Math.round((x => x)(nx.d - day0(now)) / 864e5); m.appendChild(txt('div', 'ix-next', 'Volgende bijzondere dag: ' + nx.naam + ', ' + (n === 1 ? 'morgen' : 'over ' + n + ' dagen'))); }
    el.appendChild(anim(m, 2));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  // Zon op en onder (zonsopkomstvergelijking, op een paar minuten nauwkeurig)
  IX.sun = function (date, lat, lon) {
    const r = Math.PI / 180, JD = day0(date).getTime() / 864e5 + 2440587.5 + .5;
    const n = Math.round(JD - 2451545 + .0008), Js = n - lon / 360;
    const M = (357.5291 + .98560028 * Js) % 360, C = 1.9148 * Math.sin(M * r) + .02 * Math.sin(2 * M * r) + .0003 * Math.sin(3 * M * r);
    const L = (M + C + 180 + 102.9372) % 360, Jt = 2451545 + Js + .0053 * Math.sin(M * r) - .0069 * Math.sin(2 * L * r);
    const dec = Math.asin(Math.sin(L * r) * Math.sin(23.4397 * r));
    const cw = (Math.sin(-.833 * r) - Math.sin(lat * r) * Math.sin(dec)) / (Math.cos(lat * r) * Math.cos(dec));
    const w = Math.acos(Math.max(-1, Math.min(1, cw))) / r;
    const toDate = J => new Date((J - 2440587.5) * 864e5);
    return { op: toDate(Jt - w / 360), onder: toDate(Jt + w / 360) };
  };
  const hm = d => String(d.getHours()).padStart(2, '0') + ':' + String(d.getMinutes()).padStart(2, '0');
  T.daglicht = function (s) {
    const c = window.WEATHER && WEATHER.geometry && WEATHER.geometry.coordinates;
    const lat = c ? c[1] : 51.8217, lon = c ? c[0] : 4.7736, now = new Date();
    const t = IX.sun(now, lat, lon), y = IX.sun(addD(now, -1), lat, lon);
    const len = Math.round((t.onder - t.op) / 6e4), lenY = Math.round((y.onder - y.op) / 6e4), diff = len - lenY;
    const el = h('div', 'ix-slide ix-daglicht');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Daglicht vandaag'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || (diff > 0 ? 'De dagen worden langer' : diff < 0 ? 'De dagen worden korter' : 'Even lang als gisteren')), 1));
    el.appendChild(b);
    // boog met de zon op de plek van nu
    const f = Math.max(0, Math.min(1, (now - t.op) / (t.onder - t.op))), a = Math.PI * (1 - f);
    const cx = 500 + 460 * Math.cos(a), cy = 300 - 260 * Math.sin(a), up = now > t.op && now < t.onder;
    const arc = h('div', 'ix-arc', '<svg viewBox="0 0 1000 320" preserveAspectRatio="none"><path d="M40 300 A460 260 0 0 1 960 300" fill="none" style="stroke:color-mix(in srgb, var(--gfg) 25%, transparent)" stroke-width="3" stroke-dasharray="10 12"/>' +
      '<path d="M40 300 A460 260 0 0 1 ' + cx.toFixed(1) + ' ' + cy.toFixed(1) + '" fill="none" style="stroke:var(--gbar)" stroke-width="5"/>' +
      '<line x1="0" y1="300" x2="1000" y2="300" style="stroke:color-mix(in srgb, var(--gfg) 35%, transparent)" stroke-width="2"/>' +
      '<circle cx="' + cx.toFixed(1) + '" cy="' + cy.toFixed(1) + '" r="22" style="fill:' + (up ? 'var(--gbar)' : 'color-mix(in srgb, var(--gfg) 40%, transparent)') + '"/></svg>');
    el.appendChild(anim(arc, 2));
    const figs = h('div', 'ix-sunfigs');
    const fig = (v, l, cls, extra) => { const d = h('div', cls || ''); d.appendChild(txt('b', '', v)); d.appendChild(txt('span', '', l)); if (extra) d.appendChild(txt('em', '', extra)); return d; };
    figs.append(anim(fig(hm(t.op), 'Zon op'), 3),
      anim(fig(Math.floor(len / 60) + ' u ' + (len % 60) + ' min', 'Daglicht', 'mid', diff ? (diff > 0 ? '+' : '–') + Math.abs(diff) + ' min vergeleken met gisteren' : 'net zo lang als gisteren'), 4),
      anim(fig(hm(t.onder), 'Zon onder'), 5));
    el.appendChild(figs); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  // Alleen in beeld in de dagen voor een feest- of bijzondere dag
  T.feestdag = function (s) {
    const list = IX.nextHolidays(s.dagenVooraf != null ? +s.dagenVooraf : 5).filter(x => !(s.overslaan || []).includes(x.naam));
    let x = list[0];
    if (!x) { if (!IX.editing) return null; x = IX.nextHolidays(400).filter(y => !(s.overslaan || []).includes(y.naam))[0]; if (!x) return null; }
    const el = h('div', 'ix-slide ix-feestdag');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    const wanneer = untilText(iso(x.d)) || longDate(x.d);
    b.appendChild(anim(txt('div', 'ix-kop ix-label', wanneer), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-big', x.naam), 1));
    if (x.regel) b.appendChild(anim(txt('div', 'ix-text', x.regel), 2));
    const next = list[1];
    if (next && +next.d - +x.d <= 864e5 * 2) b.appendChild(anim(txt('div', 'ix-also', 'En daarna: ' + next.naam + ', ' + longDate(next.d).toLowerCase()), 3));
    el.appendChild(b);
    el.appendChild(anim(dateBlock(iso(x.d)), 2));
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 10 };
  };

  // Vrijdag vanaf een tijd (standaard 12.00 uur): fijn weekend, met het weer voor zaterdag en zondag
  T.weekend = function (s) {
    const now = new Date(), from = +(s.vanafUur || 12);
    if (!IX.editing && !(now.getDay() === 5 && now.getHours() >= from)) return null;
    const el = h('div', 'ix-slide ix-weekend');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Het is bijna zover'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-big', s.titel || 'Fijn weekend!'), 1));
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 2));
    el.appendChild(b);
    const w = IX.weather(window.WEATHER);
    if (w && w.days.length) {
      const box = h('div', 'ix-wkdays'); let k = 3;
      w.days.filter(d => d.name === 'zaterdag' || d.name === 'zondag' || d.name === 'Zaterdag' || d.name === 'Zondag').slice(0, 2).forEach(d => {
        const c = h('div'); c.appendChild(txt('h4', '', cap(d.name))); c.insertAdjacentHTML('beforeend', IX.icon(d.i));
        c.appendChild(txt('b', '', d.max + '°')); c.appendChild(txt('span', '', d.t + ' · min ' + d.min + '°')); box.appendChild(anim(c, k++));
      });
      if (box.children.length) el.appendChild(box);
    }
    el.appendChild(foot(false));
    return { el, seconds: s.seconden || 10 };
  };

  // Wist je dat: elke ronde het volgende weetje uit de lijst
  const factAt = {};
  T.weetje = function (s) {
    const facts = (s.feiten || '').split('\n').map(x => x.trim()).filter(Boolean);
    if (!facts.length && !IX.editing) return null;
    const key = facts.join('|'), i = factAt[key] = ((factAt[key] == null ? -1 : factAt[key]) + 1) % Math.max(1, facts.length);
    const el = h('div', 'ix-slide ix-weetje ix-light' + (s.afbeelding ? ' ix-hasimg' : ''));
    if (s.afbeelding) el.appendChild(media(s.afbeelding, 'ix-side'));
    else el.appendChild(img(IX.asset + 'icoon.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Wist je dat…'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-big', facts[i] || 'Typ in de editor een of meer weetjes, één per regel.'), 1));
    if (facts.length > 1) { const d = h('div', 'ix-dots'); facts.forEach((_, j) => d.appendChild(h('i', j === i ? 'on' : ''))); b.appendChild(anim(d, 2)); }
    el.appendChild(b); el.appendChild(foot(true));
    return { el, seconds: s.seconden || 12 };
  };

  // PowerPoint: elke dia als losse afbeelding ("<naam>.dia-01.png")
  IX.expandPP = function (s) {
    const out = [], skip = s.overslaan || [];
    const n = (window.DECKS && window.DECKS[s.bestand]) || s.aantal || 0;
    for (let i = 1; i <= n; i++) {
      if (skip.indexOf(i) >= 0) continue;
      out.push(Object.assign({}, s, { type: 'media', bestand: s.bestand + '.dia-' + String(i).padStart(2, '0') + '.png', passend: 'passend', seconden: s.seconden || 8, _pp: s, _nr: i, _van: n }));
    }
    return out;
  };
  // Losse PowerPoint-dia in een lijst (bijv. in het voorbeeld): de eerste dia tonen
  // ---------- Extra sjablonen om zelf in te vullen ----------
  const linesOf = (t, max) => (t || '').split('\n').map(x => x.replace(/^[-•*]\s*/, '').trim()).filter(Boolean).slice(0, max);
  // "Kop: uitleg" -> ['Kop', 'uitleg']; zonder dubbele punt alleen een kop
  const splitColon = l => { const i = l.indexOf(':'); return i > 0 && i < 40 ? [l.slice(0, i).trim(), l.slice(i + 1).trim()] : [l, '']; };
  function head(b, s, defLabel, defTitle, d0) {
    const lab = s.label != null ? s.label : defLabel;
    if (lab) b.appendChild(anim(txt('div', 'ix-kop ix-label', lab), d0 || 0));
    const t = s.titel || defTitle;
    if (t) b.appendChild(anim(txt('div', 'ix-kop ix-title', t), (d0 || 0) + 1));
  }

  T.drieluik = function (s) {
    const hasHead = !!(s.label || s.titel);
    const el = h('div', 'ix-slide ix-drieluik' + (hasHead ? '' : ' ix-nohead'));
    if (hasHead) { const b = h('div', 'ix-head'); head(b, s, '', ''); el.appendChild(b); }
    const pics = [1, 2, 3].map(i => ({ f: s['afbeelding' + i], c: s['onderschrift' + i] })).filter(p => p.f);
    const anyCap = pics.some(p => p.c);
    const trio = h('div', 'ix-trio'); trio.style.setProperty('--n', Math.max(1, pics.length));
    (pics.length ? pics : [{}, {}, {}]).forEach((p, i) => {
      const fig = h('figure'); const ph = h('div', 'ix-ph');
      if (p.f) ph.appendChild(media(p.f, 'ix-in'));
      fig.appendChild(ph);
      if (anyCap) fig.appendChild(txt('figcaption', '', p.c || '\u00a0'));
      trio.appendChild(anim(fig, 1 + i));
    });
    trio.querySelectorAll('.ix-in').forEach(w => { w.style.position = 'absolute'; w.style.inset = '0'; w.querySelectorAll('img,video').forEach(m => { m.style.width = '100%'; m.style.height = '100%'; m.style.objectFit = 'cover'; }); });
    el.appendChild(trio); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.uitgelicht = function (s) {
    const el = h('div', 'ix-slide ix-uitgelicht');
    const full = h('div', 'ix-full'); if (s.afbeelding) full.appendChild(media(s.afbeelding, 'ix-in')); el.appendChild(full);
    full.querySelectorAll('.ix-in').forEach(w => { w.style.position = 'absolute'; w.style.inset = '0'; w.querySelectorAll('img,video').forEach(m => { m.style.width = '100%'; m.style.height = '100%'; m.style.objectFit = 'cover'; }); });
    const b = h('div', 'ix-body');
    head(b, s, 'Uitgelicht', 'Titel bij de foto');
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); bar.style.marginTop = '3cqh'; b.appendChild(bar);
    if (s.tekst) b.appendChild(anim(txt('div', 'ix-text', s.tekst), 3));
    el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  T.stappen = function (s) {
    const el = h('div', 'ix-slide ix-stappen');
    const b = h('div', 'ix-wide-body'); head(b, s, 'Zo werkt het', 'Zo werkt het');
    let steps = linesOf(s.stappen, 4).map(splitColon);
    if (!steps.length) steps = [['Eerste stap', 'Korte uitleg'], ['Tweede stap', 'Korte uitleg'], ['Derde stap', 'Korte uitleg']];
    const w = h('div', 'ix-steps'); w.style.setProperty('--n', steps.length);
    steps.forEach(([t, d], i) => {
      const c = h('div', 'ix-step'); c.appendChild(txt('b', 'ix-n', String(i + 1)));
      c.appendChild(txt('div', 'ix-st', t)); if (d) c.appendChild(txt('div', 'ix-sd', d));
      w.appendChild(anim(c, 2 + i));
    });
    b.appendChild(w); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.vergelijk = function (s) {
    const el = h('div', 'ix-slide ix-vergelijk');
    const b = h('div', 'ix-wide-body'); head(b, s, 'Vergelijk', 'Wat is het verschil?');
    const cols = h('div', 'ix-cols');
    [['kopLinks', 'puntenLinks', 'Eerst'], ['kopRechts', 'puntenRechts', 'Nu']].forEach(([k, p, def], i) => {
      const c = h('div', 'ix-col'); c.appendChild(txt('div', 'ix-ch', s[k] || def));
      const pts = linesOf(s[p], 5); const ul = h('ul', 'ix-list');
      (pts.length ? pts : ['Punt', 'Punt']).forEach(l => ul.appendChild(txt('li', '', l)));
      c.appendChild(ul); cols.appendChild(anim(c, 2 + i));
    });
    b.appendChild(cols); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.collega = function (s) {
    const el = h('div', 'ix-slide ix-collega' + (s.afbeelding ? '' : ' ix-noimg'));
    if (s.afbeelding) { const p = h('div', 'ix-pic'); p.appendChild(img(IX.file(s.afbeelding))); el.appendChild(anim(p, 1)); }
    else el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Nieuwe collega'), 0));
    const n = anim(txt('div', 'ix-kop ix-name', s.naam || 'Naam'), 1); b.appendChild(n);
    if (s.functie) b.appendChild(anim(txt('div', 'ix-role', s.functie), 2));
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 3); b.appendChild(bar);
    const facts = linesOf(s.tekst, 4);
    if (facts.length) { const ul = h('ul', 'ix-list'); facts.forEach((l, i) => ul.appendChild(anim(txt('li', '', l), 4 + i))); b.appendChild(ul); }
    el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14, fit: n };
  };

  T.tijdlijn = function (s) {
    const el = h('div', 'ix-slide ix-tijdlijn');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-wide-body'); head(b, s, 'Tijdlijn', 'Hoe het zo gekomen is');
    let pts = linesOf(s.momenten, 5).map(splitColon);
    if (!pts.length) pts = [['Jaar', 'Wat er gebeurde'], ['Jaar', 'Wat er gebeurde'], ['Jaar', 'Wat er gebeurde'], ['Nu', 'Waar we nu staan']];
    const line = h('div', 'ix-line'); line.style.setProperty('--n', pts.length);
    pts.forEach(([y, t], i) => { const p = h('div', 'ix-tp'); p.appendChild(txt('b', '', y)); if (t) p.appendChild(txt('span', '', t)); line.appendChild(anim(p, 2 + i)); });
    b.appendChild(line); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.lijst = function (s) {
    const el = h('div', 'ix-slide ix-lijst');
    const b = h('div', 'ix-wide-body'); head(b, s, 'Goed om te weten', 'Titel van de lijst');
    let pts = linesOf(s.punten, 8); if (!pts.length) pts = ['Eerste punt', 'Tweede punt', 'Derde punt'];
    const ul = h('ul', 'ix-list' + (pts.length <= 4 ? ' ix-one' : ''));
    pts.forEach((l, i) => ul.appendChild(anim(txt('li', '', l), 2 + i)));
    b.appendChild(ul); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.quiz = function (s) {
    const secs = s.seconden || 16;
    const el = h('div', 'ix-slide ix-quiz');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-wide-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Quiz'), 0));
    const q = anim(txt('div', 'ix-kop ix-q', s.vraag || 'Hier komt de vraag?'), 1); b.appendChild(q);
    const opts = linesOf(s.opties, 3), ans = (s.antwoord || '').trim();
    const letters = ['A', 'B', 'C'];
    if (opts.length) {
      const w = h('div', 'ix-opts'); w.style.setProperty('--n', opts.length);
      opts.forEach((o, i) => {
        const c = h('div', 'ix-opt'); c.appendChild(txt('i', '', letters[i])); c.appendChild(txt('span', '', o));
        if (ans && (ans.toUpperCase() === letters[i] || ans.toLowerCase() === o.toLowerCase())) c.classList.add('ix-right');
        w.appendChild(anim(c, 2 + i));
      });
      b.appendChild(w);
    }
    const right = opts.find((o, i) => ans.toUpperCase() === letters[i]);
    const a = h('div', 'ix-ans'); a.appendChild(txt('b', '', 'Antwoord: ')); a.appendChild(document.createTextNode(right || ans || 'het antwoord'));
    b.appendChild(a);
    el.appendChild(b);
    const wait = h('div', 'ix-wait'); wait.appendChild(h('div')); el.appendChild(wait);
    const half = Math.round(secs * 0.55); el.style.setProperty('--half', half + 's');
    setTimeout(() => el.classList.add('ix-reveal'), half * 1000);
    el.appendChild(foot(false));
    return { el, seconds: secs, fit: q };
  };

  T.programma = function (s) {
    const rows = linesOf(s.regels, 7).map(l => { const m = l.match(/^(\d{1,2}[.:]\d{2}(?:\s*[-–]\s*\d{1,2}[.:]\d{2})?)\s*[-–:]?\s*(.*)$/); return m ? [m[1], m[2]] : ['', l]; });
    const el = h('div', 'ix-slide ix-programma' + (rows.length > 5 ? ' ix-many' : ''));
    const b = h('div', 'ix-wide-body'); head(b, s, 'Programma', 'Naam van de dag of het evenement');
    const list = rows.length ? rows : [['09.00', 'Eerste onderdeel'], ['10.30', 'Tweede onderdeel'], ['12.00', 'Lunch']];
    const p = h('div', 'ix-prog');
    list.forEach(([t, x], i) => { const r = h('div', 'ix-pr'); r.appendChild(txt('b', '', t)); r.appendChild(txt('span', '', x)); p.appendChild(anim(r, 2 + i)); });
    b.appendChild(p); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 14 };
  };

  T.logos = function (s) {
    const el = h('div', 'ix-slide ix-logos');
    const b = h('div', 'ix-wide-body'); head(b, s, 'Zij gingen je voor', 'Onze klanten');
    const list = (s.afbeeldingen || []).slice(0, 8);
    const g = h('div', 'ix-lgrid'); g.style.setProperty('--n', Math.min(4, Math.max(list.length, list.length ? 1 : 4)));
    (list.length ? list : ['', '', '', '']).forEach((f, i) => { const c = h('div', 'ix-lg'); if (f) c.appendChild(img(IX.file(f))); g.appendChild(anim(c, 2 + i)); });
    b.appendChild(g); el.appendChild(b); el.appendChild(foot(false));
    return { el, seconds: s.seconden || 12 };
  };

  // Webpagina, live: de echte pagina in een frame. Websites weigeren dat meestal; het programma haalt die
  // weigering op de tv uit het antwoord van de site (via de debugpoort van de speler).
  // Webpagina, weergave "beeld": het programma laadt de pagina in een onzichtbare Edge met een bewaard profiel
  // en zet elke seconde een beeld in web-beeld.jpg naast de speler; deze dia toont dat beeld.
  // Tot er iets te zien is, staat de laadpagina in beeld.
  IX.webUrl = u => { u = (u || '').trim(); if (!u) return ''; if (!/^[a-z]+:\/\//i.test(u)) u = 'https://' + u; return /^https?:\/\/[^\s|]+$/i.test(u) ? u : ''; };
  T.webpagina = function (s) {
    const url = IX.webUrl(s.url);
    if (!IX.editing && (!url || navigator.onLine === false)) return null;
    let host = ''; try { host = new URL(url).hostname.replace(/^www\./, ''); } catch (e) {}
    const el = h('div', 'ix-slide ix-webpagina');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-label', s.label || 'Webpagina'), 0));
    b.appendChild(anim(txt('div', 'ix-kop ix-title', s.titel || host || 'Nog geen adres'), 1));
    b.appendChild(anim(txt('div', 'ix-url', IX.editing ? (url ? 'Op de tv staat hier de pagina ' + url : 'Vul een webadres in') : url), 2));
    if (!IX.editing) { const l = h('div', 'ix-load'); l.append(h('i'), h('i'), h('i')); b.appendChild(anim(l, 3)); }
    el.appendChild(b); el.appendChild(foot(false));
    if (!IX.editing && url && location.protocol === 'file:' && s.weergave !== 'beeld') {
      const frame = () => {
        const f = h('iframe', 'ix-live');
        f.setAttribute('sandbox', 'allow-scripts allow-same-origin allow-forms');   // geen allow-top-navigation: de site kan de speler niet wegsturen
        f.setAttribute('allow', 'autoplay; fullscreen; encrypted-media');
        f.tabIndex = -1; f.setAttribute('aria-hidden', 'true'); f.setAttribute('scrolling', 'no');
        return f;
      };
      let fr = frame();
      const speed = +s.scrollen || 0;
      // Automatisch scrollen: het script dat het programma in de pagina zet, wacht op deze boodschap.
      // Pas als de pagina geladen is én de dia in beeld staat (hij kan van tevoren geladen worden).
      let loaded = false, shown = false;
      const go = () => { const f = fr; if (speed > 0 && loaded && shown) [0, 1000, 3000].forEach(ms => setTimeout(() => { try { f.contentWindow.postMessage({ ixScroll: speed }, '*'); } catch (e) {} }, ms)); };
      el._shown = () => { shown = true; go(); };
      fr.onload = () => { if (loaded) return; loaded = true; setTimeout(() => fr.classList.add('on'), 400); go(); };
      fr.src = url; el.appendChild(fr);
      // Verversen: de pagina opnieuw laden in een tweede frame eronder en pas wisselen als die geladen is (geen wit beeld)
      const every = (+s.verversen || 0) * 1000;
      let busy = false;
      const refresh = every > 0 && setInterval(() => {
        if (!el.isConnected) { if (fr.dataset.seen) clearInterval(refresh); return; }
        if (!loaded || busy) return;
        busy = true;
        const n = frame(); n.style.zIndex = 0;
        const give = setTimeout(() => { n.remove(); busy = false; }, 25000);   // laadt hij niet, dan de oude laten staan
        n.onload = () => {
          clearTimeout(give);
          setTimeout(() => {
            if (!el.isConnected) { n.remove(); busy = false; return; }
            const old = fr; n.classList.add('on'); n.dataset.seen = 1; fr = n; go();
            setTimeout(() => { old.src = 'about:blank'; old.remove(); n.style.zIndex = ''; busy = false; }, 900);
          }, 600);
        };
        n.src = url; el.insertBefore(n, fr);
      }, every);
      // Pakt de pagina de focus, dan teruggeven: pijltjes en een presenter horen bij de dia's
      const keep = () => setTimeout(() => { if (el.isConnected && document.activeElement && document.activeElement.tagName === 'IFRAME') { document.activeElement.blur(); window.focus(); } }, 0);
      window.addEventListener('blur', keep);
      const stop = setInterval(() => { if (!el.isConnected && fr.dataset.seen) { window.removeEventListener('blur', keep); clearInterval(stop); clearInterval(refresh); el.querySelectorAll('iframe').forEach(f => { f.src = 'about:blank'; }); } if (el.isConnected) fr.dataset.seen = 1; }, 1000);
    } else if (!IX.editing && url && location.protocol === 'file:') {
      const live = h('img', 'ix-live'); live.alt = ''; el.appendChild(live);
      let seen = false;
      const pull = () => {
        if (el.isConnected) seen = true; else if (seen) return;   // dia weer weg: stoppen
        const n = new Image();
        n.onload = () => { if (!el.isConnected) { if (!seen) setTimeout(pull, 700); return; } live.src = n.src; live.classList.add('on'); setTimeout(pull, 1000); };
        n.onerror = () => setTimeout(pull, 700);
        n.src = 'web-beeld.jpg?' + Date.now();
      };
      setTimeout(pull, 1200);   // het programma ruimt eerst het beeld van een vorige pagina op
    }
    return { el, seconds: s.seconden || 30 };
  };

  T.powerpoint = function (s) { const x = IX.expandPP(s)[0]; return x ? T.media(x) : null; };

  // ---------- Kleurpaletten ----------
  // Per dia (of per map) een merk en een uitvoering. De kleuren staan als rollen in de CSS (.ix-p-<merk>),
  // de uitvoering kiest de ondergrond (.ix-g<d|m|l|b|h>). Zonder keuze: Intermix en de ondergrond van het sjabloon.
  IX.palettes = {
    intermix: { naam: 'Intermix', mark: true, kleuren: ['#06272E', '#265566', '#00AEC7', '#FE931F', '#F6F6F6'],
                logo: { d: 'logo-wit.png', m: 'logo-wit.png', l: 'logo-kleur.png', b: 'logo-wit.png', h: 'logo-wit.png' } },
    pimmix: { naam: 'Pimmix', kleuren: ['#160C3B', '#522AC1', '#EF3E7B', '#34D2DB', '#ECC858'],
              logo: { d: 'logo-pimmix-wit.png', m: 'logo-pimmix-wit.png', l: 'logo-pimmix-kleur.png', b: 'logo-pimmix-wit.png', h: 'logo-pimmix-wit.png' } },
    ezmix: { naam: 'EZ-Mix', kleuren: ['#000000', '#00A9C6', '#D43A1E', '#F4F4F4'],
             logo: { d: 'logo-ezmix-wit.png', m: 'logo-ezmix-wit.png', l: 'logo-ezmix-kleur.png', b: 'logo-ezmix-kleur.png', h: 'logo-ezmix-helewit.png' } },
    ijzersterk: { naam: 'IJzersterk', kleuren: ['#282961', '#ED722C', '#1D1D1B', '#F6F6F6'],
                  logo: { d: 'logo-ijzersterk-oranje.png', m: 'logo-ijzersterk-oranje.png', l: 'logo-ijzersterk-kleur.png', b: 'logo-ijzersterk-wit.png', h: 'logo-ijzersterk-wit.png' } }
  };
  // Uitvoeringen die je kunt kiezen. Leeg = zoals het sjabloon.
  IX.variants = { donker: 'd', licht: 'l', kleur: 'b' };
  const KIND = { weer: 'm', agenda: 'm', vandaag: 'm', daglicht: 'm', referentie: 'l', vacature: 'l', weetje: 'l', verjaardag: 'b', feestdag: 'b', weekend: 'h', stappen: 'l', lijst: 'l', logos: 'l', collega: 'b', quiz: 'm', programma: 'm' };
  IX.baseKind = s => s.type === 'tekst' ? ({ blauw: 'b', oranje: 'h', wit: 'l' }[s.kleur] || 'd') : (KIND[s.type] || 'd');
  // Stijl van de map, ingevuld door IX.arrange (of IX.inherit in de editor)
  IX.folderStyle = new WeakMap();
  IX.inherit = function (doc) {
    const ms = (doc && doc.mappen) || [], ids = ms.map(m => m.id);
    ((doc && doc.dias) || []).forEach(s => { const m = ms[Math.max(0, ids.indexOf(s.map))]; if (m) IX.folderStyle.set(s, m); });
  };
  // Stijlinstellingen die een dia van zijn map overneemt als hij ze zelf niet heeft
  IX.styleKeys = ['palet', 'uitvoering', 'achtergrondFoto', 'dimmen', 'accent', 'logoPlek', 'logoMaat', 'overgang', 'snelheid'];
  IX.styleOf = function (s) {
    const f = IX.folderStyle.get(s._pp || s) || {}, o = s._pp || s;
    const pick = k => o[k] != null && o[k] !== '' ? o[k] : f[k] != null && f[k] !== '' ? f[k] : '';
    const palet = IX.palettes[s.palet] ? s.palet : IX.palettes[f.palet] ? f.palet : 'intermix';
    const v = s.uitvoering || f.uitvoering;
    return { palet, kind: IX.variants[v] || IX.baseKind(s), bg: pick('achtergrondFoto'), dim: pick('dimmen'), accent: pick('accent'),
             logo: pick('logoPlek'), logoMaat: pick('logoMaat'), overgang: pick('overgang'), snelheid: pick('snelheid') };
  };
  const LOGO_ZOOM = { klein: .72, groot: 1.5 };
  // Leesbare tekstkleur op een kleur (wit of donker)
  IX.onColor = function (hex) {
    const m = /^#?([0-9a-f]{6})$/i.exec(hex || ''); if (!m) return '#fff';
    const n = parseInt(m[1], 16), c = [n >> 16, (n >> 8) & 255, n & 255].map(v => { v /= 255; return v <= .03928 ? v / 12.92 : Math.pow((v + .055) / 1.055, 2.4); });
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2] > .4 ? '#06272E' : '#fff';
  };
  IX.applyStyle = function (el, s) {
    const st = IX.styleOf(s), P = IX.palettes[st.palet];
    el.classList.remove('ix-light');
    el.classList.add('ix-g' + st.kind);
    if (st.kind === 'l') el.classList.add('ix-light');
    if (st.palet !== 'intermix') el.classList.add('ix-p-' + st.palet);
    el.querySelectorAll('img.ix-logo').forEach(i => { i.src = IX.asset + P.logo[st.kind]; });
    el.querySelectorAll('img.ix-mark').forEach(i => { if (!P.mark) i.remove(); else i.src = IX.asset + (st.kind === 'l' ? 'icoon.png' : 'icoon-wit.png'); });
    // Accentkleur: streepjes, kopjes en datumblokken
    if (/^#[0-9a-f]{6}$/i.test(st.accent)) {
      ['--gbar', '--glab', '--chip', '--barbrand', '--labdark', '--lablight', '--labmid'].forEach(k => el.style.setProperty(k, st.accent));
      el.style.setProperty('--onchip', IX.onColor(st.accent));
    }
    // Eigen achtergrond (foto of video), gedimd met de ondergrondkleur
    if (st.bg && s.type !== 'powerpoint') {
      const bg = h('div', 'ix-bgown'); bg.appendChild(media(st.bg, ''));
      const dim = h('div', 'ix-bgdim'); dim.style.opacity = Math.max(0, Math.min(90, st.dim === '' ? 45 : +st.dim)) / 100;
      bg.appendChild(dim); el.insertBefore(bg, el.firstChild); el.classList.add('ix-hasbg');
    }
    // Logo: andere hoek, andere maat of weg
    const lg = el.querySelector('.ix-foot img.ix-logo');
    if (st.logo === 'geen') el.classList.add('ix-logo-geen');
    else if (/^(lb|rb|lo|ro)$/.test(st.logo)) {
      const i = lg || img(IX.asset + P.logo[st.kind], 'ix-logo');
      i.classList.add('ix-cl', 'ix-cl-' + st.logo);
      el.appendChild(i); el.classList.add('ix-logo-moved', 'ix-logo-' + st.logo);
    }
    const z = LOGO_ZOOM[st.logoMaat]; if (z) el.querySelectorAll('img.ix-logo').forEach(i => { i.style.zoom = z; });
    // Focuspunt per foto: dat deel blijft in beeld bij bijsnijden
    const fs = IX.folderStyle.get(s._pp || s) || {}, F = Object.assign({}, fs.focus, (s._pp || s).focus);
    if (Object.keys(F).length) el.querySelectorAll('img, video').forEach(m => {
      let name = ''; try { name = decodeURIComponent((m.getAttribute('src') || '').split('/').pop()); } catch (e) { return; }
      if (F[name]) { m.style.objectPosition = F[name]; m.style.transformOrigin = F[name]; }
    });
    // Eigen elementen en verschoven onderdelen van het sjabloon
    IX.applyParts(el, s);
    IX.renderElements(el, s);
  };
  // Welke overgang en hoe snel, voor een dia (eigen, dan de map, dan het scherm)
  const TR_SECS = { snel: .5, normaal: .9, langzaam: 1.6 };
  IX.transitionOf = function (s, def) {
    const st = IX.styleOf(s); def = def || {};
    const name = st.overgang || def.overgang || 'vervagen', speed = st.snelheid || def.snelheid || 'normaal';
    return { name, secs: name === 'geen' ? 0 : (TR_SECS[speed] || .9) * (name === 'vervagen' ? 1 : 1.1) };
  };
  IX.setTransition = function (el, tr) {
    ['schuif', 'omhoog', 'zoom', 'geen'].forEach(n => el.classList.remove('ix-tr-' + n));
    if (tr.name !== 'vervagen') el.classList.add('ix-tr-' + tr.name);
    el.style.setProperty('--trs', tr.secs + 's');
  };

  IX.types = {
    nieuws: 'Nieuws', evenement: 'Evenement', verjaardag: 'Verjaardag', welkom: 'Welkom', vacature: 'Vacature',
    cijfers: 'Cijfers', agenda: 'Agenda', tekst: 'Tekst', aftellen: 'Aftellen', klok: 'Klok', fotomuur: 'Fotomuur', vandaag: 'Vandaag',
    livenieuws: 'Live nieuws', powerpoint: 'PowerPoint', kalender: 'Kalender', daglicht: 'Daglicht', feestdag: 'Feestdagen',
    weekend: 'Weekend', weetje: 'Wist je dat', referentie: 'Referentie', weer: 'Weer', media: 'Afbeelding of video',
    drieluik: 'Drie foto\'s', uitgelicht: 'Grote foto', stappen: 'Stappenplan', vergelijk: 'Vergelijken', collega: 'Nieuwe collega',
    tijdlijn: 'Tijdlijn', lijst: 'Lijst', quiz: 'Quiz', programma: 'Programma', logos: 'Logo\'s', webpagina: 'Webpagina', vergadering: 'Vergaderruimte', ontwerp: 'Eigen ontwerp'
  };

  // Is een dia nu zichtbaar? (aan/uit, vanaf/tot met tijd, evenement tot en met zijn dag, verjaardag alleen op de dag)
  IX.visible = function (s, now) {
    now = now || new Date();
    if (s.aan === false) return false;
    const at = (d, t, end) => new Date(d + 'T' + (t || (end ? '23:59:59' : '00:00')));
    if (s.van && at(s.van, s.vanTijd, false) > now) return false;
    if (s.tot && at(s.tot, s.totTijd, true) < now) return false;
    if ((s.type === 'evenement' || s.type === 'aftellen') && s.datum && !s.tot && at(s.datum, null, true) < now) return false;
    if (s.type === 'verjaardag' && s.datum) {
      const d = parseDate(s.datum);
      if (d.getDate() !== now.getDate() || d.getMonth() !== now.getMonth()) return false;
      if (s.jaarlijks === false && d.getFullYear() !== now.getFullYear()) return false;
    }
    return true;
  };

  // Mappen en "tonen op": geeft de dia's in afspeelvolgorde (per map), alleen die voor deze tv.
  IX.forTv = (list, tv) => !list || !list.length || !tv || list.indexOf(tv) >= 0;
  // Een presentatie (map met presentatie: true) met de hand afspelen: alle dia's die aan staan, in volgorde.
  IX.presentation = function (doc, id) {
    const m = ((doc && doc.mappen) || []).find(x => x.id === id);
    if (!m) return [];
    IX.inherit(doc);
    const out = [];
    ((doc && doc.dias) || []).forEach(s => {
      if (s.map !== id || s.aan === false) return;
      if (s.type === 'powerpoint') IX.expandPP(s).forEach(x => out.push(x)); else out.push(s);
    });
    return out;
  };

  // Per map de dia's die op deze tv spelen: [{ id, dias: [...] }, ...] in de volgorde van de mappen
  IX.arrangeGroups = function (doc, tv, onlyFolders) {
    const dias = (doc && doc.dias) || [];
    const mappen = doc && doc.mappen && doc.mappen.length ? doc.mappen : [{ id: '', naam: '' }];
    const ids = mappen.map(m => m.id), groups = [];
    IX.inherit(doc);
    mappen.forEach(m => {
      if (m.aan === false || !IX.forTv(m.tvs, tv)) return;
      const asked = onlyFolders && onlyFolders.length;
      if (asked && onlyFolders.indexOf(m.id) < 0) return;
      // Een presentatie speelt alleen als je hem presenteert of hem bij "Alleen bepaalde mappen" kiest
      if (m.presentatie && !asked) return;
      const out = [];
      dias.forEach(s => {
        const mid = ids.indexOf(s.map) >= 0 ? s.map : ids[0];
        if (mid !== m.id || !IX.forTv(s.tvs, tv)) return;
        if (s.type === 'powerpoint') IX.expandPP(s).forEach(x => out.push(x)); else out.push(s);
      });
      if (out.length) groups.push({ id: m.id, dias: out });
    });
    return groups;
  };
  IX.arrange = (doc, tv, onlyFolders) => [].concat(...IX.arrangeGroups(doc, tv, onlyFolders).map(g => g.dias));
  // Mappen door elkaar (volgorde: 'willekeurig'): elke ronde een nieuwe volgorde van de mappen; binnen een map blijft de volgorde.
  // Na het einde van een ronde begint de volgende niet met dezelfde map.
  IX.shuffles = doc => !!(doc && doc.volgorde === 'willekeurig');
  IX.shuffled = function (doc, tv, onlyFolders, lastMap) {
    const g = IX.arrangeGroups(doc, tv, onlyFolders);
    for (let k = g.length - 1; k > 0; k--) { const j = Math.floor(Math.random() * (k + 1)); [g[k], g[j]] = [g[j], g[k]]; }
    if (g.length > 1 && lastMap !== undefined && g[0].id === lastMap) g.push(g.shift());
    return [].concat(...g.map(x => x.dias));
  };

  // ---------- Eigen elementen op een dia (tekstvakken, vormen, lijnen, foto's, iconen, QR-codes) ----------
  // s.elementen = [{ id, soort, x, y, w, h (procenten van de dia), draai, spiegelH, spiegelV, dekking, verborgen, vast, ..., anim }]
  // Volgorde in de lijst = laag (de laatste ligt bovenop). s.delen = { sleutel: { x, y, s } } verschuift onderdelen van het sjabloon.
  const ELCSS = `
  .ix-els { position: absolute; inset: 0; z-index: 5; pointer-events: none; }
  .ix-el { position: absolute; }
  .ix-el.ix-hasin { opacity: 0; }
  .ix-slide.on .ix-el.ix-hasin { opacity: 1; }
  .ix-slide.on .ix-el { animation: var(--anim, none); }
  .ix-em, .ix-ec { position: absolute; inset: 0; }
  .ix-slide.on .ix-em { animation: var(--emph, none); }
  .ix-ec > svg { position: absolute; inset: 0; width: 100%; height: 100%; overflow: visible; display: block; }
  .ix-ec.ix-img { overflow: hidden; }
  .ix-ec.ix-img > div, .ix-ec.ix-img img, .ix-ec.ix-img video { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; }
  .ix-ec.ix-img.ix-contain img, .ix-ec.ix-img.ix-contain video { object-fit: contain; }
  .ix-ec.ix-qrc { background: #fff; border-radius: .6cqh; }
  .ix-ec.ix-qrc svg { position: absolute; inset: 0; width: 100%; height: 100%; }
  .ix-ec.ix-t { bottom: auto; min-height: 100%; font-family: var(--body); font-weight: 400; line-height: 1.2; overflow-wrap: break-word; color: var(--gfg); }
  .ix-ec.ix-t.ix-kopf { font-family: var(--kop); font-weight: var(--kopw); line-height: 1.05; }
  .ix-ec.ix-t.ix-panel { padding: .45em .7em; border-radius: .35em; }
  .ix-ec.ix-t p, .ix-ec.ix-t div { margin: 0; }
  .ix-ec.ix-t ul, .ix-ec.ix-t ol { margin: 0; padding-left: 1.25em; }
  .ix-ec.ix-t b, .ix-ec.ix-t strong { font-weight: 700; }
  .ix-ec.ix-t.ix-kopf b, .ix-ec.ix-t.ix-kopf strong { font-weight: 800; }
  .ix-ec.ix-t mark { color: inherit; padding: 0 .12em; margin: 0 -.06em; -webkit-box-decoration-break: clone; box-decoration-break: clone;
                     background: linear-gradient(var(--m, #FE931F), var(--m, #FE931F)) 0 88% / 100% 48% no-repeat; }
  .ix-slide.on .ix-hlanim mark { animation: ixMark .9s cubic-bezier(.2,.7,.2,1) var(--md, .6s) both; }
  @keyframes ixMark { from { background-size: 0% 48%; } }
  .ix-tsplit .ix-w { display: inline-block; opacity: 0; white-space: pre; }
  .ix-slide.on .ix-tsplit .ix-w { animation: ixWord .6s cubic-bezier(.2,.7,.2,1) both; animation-delay: calc(var(--tb, 0s) + var(--i, 0) * var(--ts, .08s)); }
  .ix-slide.on .ix-tsplit.ix-typ .ix-w { animation-name: ixType; animation-duration: .01s; }
  @keyframes ixWord { from { opacity: 0; transform: translateY(.45em); } to { opacity: 1; transform: none; } }
  @keyframes ixType { from { opacity: 0; } to { opacity: 1; } }
  .ix-draw .ix-s { stroke-dasharray: 1; stroke-dashoffset: 1; fill-opacity: 0; }
  .ix-slide.on .ix-draw .ix-s { animation: ixDraw var(--dd, 1s) cubic-bezier(.45,0,.25,1) var(--dl, 0s) both, ixDrawFill .5s ease calc(var(--dl, 0s) + var(--dd, 1s) * .8) both; }
  @keyframes ixDraw { to { stroke-dashoffset: 0; } }
  @keyframes ixDrawFill { to { fill-opacity: 1; } }
  @keyframes ixInFade { from { opacity: 0; } }
  @keyframes ixInUp { from { opacity: 0; transform: translateY(7cqh); } }
  @keyframes ixInDown { from { opacity: 0; transform: translateY(-7cqh); } }
  @keyframes ixInL { from { opacity: 0; transform: translateX(-9cqw); } }
  @keyframes ixInR { from { opacity: 0; transform: translateX(9cqw); } }
  @keyframes ixInZoom { from { opacity: 0; transform: scale(.55); } }
  @keyframes ixInPop { 0% { opacity: 0; transform: scale(.3); } 55% { opacity: 1; transform: scale(1.08); } 78% { transform: scale(.97); } 100% { transform: none; } }
  @keyframes ixInWipe { from { clip-path: inset(0 100% 0 0); } to { clip-path: inset(0 0 0 0); } }
  @keyframes ixOutFade { to { opacity: 0; } }
  @keyframes ixOutAway { to { opacity: 0; transform: translateX(-9cqw); } }
  @keyframes ixOutZoom { to { opacity: 0; transform: scale(.55); } }
  @keyframes ixPulse { 50% { transform: scale(1.07); } }
  @keyframes ixFloat { 50% { transform: translateY(-1.6cqh); } }
  @keyframes ixSpin { to { transform: rotate(360deg); } }
  @keyframes ixSwing { 25% { transform: rotate(-6deg); } 75% { transform: rotate(6deg); } }
  /* Stilstaand (editor): alles meteen op zijn eindplek */
  .ix-static, .ix-static * { transition: none !important; }
  .ix-static *:not(.ix-el):not(.ix-em):not(.ix-w):not(.ix-s):not(mark) { animation-duration: 0s !important; animation-delay: 0s !important; }
  .ix-static .ix-el, .ix-static .ix-em, .ix-static .ix-w, .ix-static .ix-s, .ix-static mark { animation: none !important; }
  .ix-static .ix-el.ix-hasin, .ix-static .ix-tsplit .ix-w { opacity: 1; }
  .ix-static .ix-draw .ix-s { stroke-dashoffset: 0; fill-opacity: 1; }
  .ix-static .ix-progress { display: none; }
  .ix-ghost { opacity: .3; }
  `;
  { const st2 = document.createElement('style'); st2.textContent = ELCSS; document.head.appendChild(st2); }

  // Kleuren: een eigen hex-kleur, of een rol uit het merk zodat het meekleurt met de stijl
  IX.colorRoles = { tekst: 'var(--gfg)', accent: 'var(--gbar)', kop: 'var(--glab)', ondergrond: 'var(--g)', kaart: 'var(--card)', wit: '#fff', zwart: '#000' };
  const col = (c, dflt) => c === 'geen' ? 'none' : IX.colorRoles[c] || (/^#[0-9a-f]{3,8}$/i.test(c || '') ? c : (dflt || 'var(--gfg)'));

  // Iconen (24x24, lijnen)
  IX.icons = {
    vinkje: '<path d="M20 6 9 17l-5-5"/>',
    kruis: '<path d="M18 6 6 18M6 6l12 12"/>',
    plus: '<path d="M12 5v14M5 12h14"/>',
    pijl: '<path d="M5 12h14M12 5l7 7-7 7"/>',
    ster: '<path d="M12 2.5l2.9 6 6.6.9-4.8 4.6 1.2 6.5L12 17.4l-5.9 3.1 1.2-6.5-4.8-4.6 6.6-.9z"/>',
    hart: '<path d="M12 20.5s-8.5-5-8.5-11A4.8 4.8 0 0 1 12 6.6a4.8 4.8 0 0 1 8.5 2.9c0 6-8.5 11-8.5 11z"/>',
    info: '<circle cx="12" cy="12" r="9.5"/><path d="M12 16.5v-5M12 7.8v.1"/>',
    klok: '<circle cx="12" cy="12" r="9.5"/><path d="M12 6.5V12l3.5 2"/>',
    kalender: '<rect x="3" y="4.5" width="18" height="17" rx="2"/><path d="M16 2.5v4M8 2.5v4M3 10h18"/>',
    persoon: '<circle cx="12" cy="8" r="4"/><path d="M4.5 21a7.5 7.5 0 0 1 15 0"/>',
    mensen: '<circle cx="9" cy="8" r="3.5"/><path d="M2.5 20.5a6.5 6.5 0 0 1 13 0"/><path d="M16 4.6a3.5 3.5 0 0 1 0 6.8M18.5 20.5a6.5 6.5 0 0 0-3-5.5"/>',
    telefoon: '<path d="M21 16.4v3a2 2 0 0 1-2.2 2A19.5 19.5 0 0 1 2.6 5.2 2 2 0 0 1 4.6 3h3a2 2 0 0 1 2 1.7l.5 2.8a2 2 0 0 1-.6 1.8L8.1 10.7a15 15 0 0 0 5.2 5.2l1.4-1.4a2 2 0 0 1 1.8-.6l2.8.5a2 2 0 0 1 1.7 2z"/>',
    mail: '<rect x="2.5" y="4.5" width="19" height="15" rx="2"/><path d="M3 6.5l9 6.5 9-6.5"/>',
    locatie: '<path d="M19.5 10c0 6-7.5 12-7.5 12S4.5 16 4.5 10a7.5 7.5 0 0 1 15 0z"/><circle cx="12" cy="10" r="2.8"/>',
    lamp: '<path d="M9 18h6M10 21.5h4M12 2.5a6.8 6.8 0 0 0-4 12.3c.7.6 1 1.4 1 2.2h6c0-.8.3-1.6 1-2.2a6.8 6.8 0 0 0-4-12.3z"/>',
    praat: '<path d="M21 15a2 2 0 0 1-2 2H8l-5 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/>',
    beker: '<path d="M8 21h8M12 16.5V21M7 3.5h10v5a5 5 0 0 1-10 0zM17 5h3v1.5a3.5 3.5 0 0 1-3.5 3.5M7 5H4v1.5A3.5 3.5 0 0 0 7.5 10"/>',
    kar: '<circle cx="9" cy="20" r="1.4"/><circle cx="18" cy="20" r="1.4"/><path d="M2 3h3l2.6 12.2a1 1 0 0 0 1 .8h9.7a1 1 0 0 0 1-.8L21 7H5.9"/>',
    cadeau: '<rect x="3" y="8" width="18" height="4.5" rx="1"/><path d="M12 8v13.5M19.5 12.5V21h-15v-8.5M12 8S10.5 3 7.8 3a2.5 2.5 0 0 0 0 5M12 8s1.5-5 4.2-5a2.5 2.5 0 0 1 0 5"/>',
    groei: '<path d="M21.5 7l-8 8-5-5L2.5 16M15.5 7h6v6"/>',
    wifi: '<path d="M5 12.6a10 10 0 0 1 14 0M8.5 16.1a5 5 0 0 1 7 0M2 9a14.5 14.5 0 0 1 20 0M12 20h.01"/>',
    duim: '<path d="M7 10.5v11M15 5.9 14 10h5.8a2 2 0 0 1 1.9 2.5l-2.3 8a2 2 0 0 1-1.9 1.5H4a2 2 0 0 1-2-2v-7.5a2 2 0 0 1 2-2h2.8a2 2 0 0 0 1.8-1.1L12 2.5a3 3 0 0 1 3 3.4z"/>'
  };

  // Punten van een veelhoek of ster in een vak van W x H, met marge i
  function polyPts(n, W, H, i, star) {
    const cx = W / 2, cy = H / 2, rx = W / 2 - i, ry = H / 2 - i, pts = [], k = star ? n * 2 : n;
    for (let j = 0; j < k; j++) {
      const a = -Math.PI / 2 + j * 2 * Math.PI / k, f = star && j % 2 ? .45 : 1;
      pts.push((cx + Math.cos(a) * rx * f).toFixed(2) + ',' + (cy + Math.sin(a) * ry * f).toFixed(2));
    }
    return pts.join(' ');
  }
  function dashOf(e, sw) {
    if (e.streep === 'gestreept') return ' stroke-dasharray="' + (sw * 3) + ' ' + (sw * 2) + '"';
    if (e.streep === 'gestippeld') return ' stroke-dasharray="0.01 ' + (sw * 2.2) + '" stroke-linecap="round"';
    return '';
  }
  // Vorm of lijn als SVG; eenheden: de dia is 1600 x 900 (16:9)
  function shapeSvg(e) {
    const W = Math.max(1, e.w * 16), H = Math.max(1, e.h * 9);
    const hasStroke = e.soort === 'lijn' || (e.rand && e.rand !== 'geen');
    const sw = hasStroke ? Math.max(.5, (e.dikte != null ? +e.dikte : e.soort === 'lijn' ? .6 : .4) * 9) : 0, i = sw / 2;
    const fill = e.soort === 'lijn' ? 'none' : col(e.vulling || (e.vulling === '' ? '' : 'accent'), 'var(--gbar)');
    const st = 'style="fill:' + (e.vulling === 'geen' ? 'none' : fill) + ';stroke:' + (hasStroke ? col(e.rand, 'var(--gfg)') : 'none') + ';stroke-width:' + sw + '"';
    const common = ' class="ix-s" pathLength="1" ' + st + dashOf(e, sw) + ' stroke-linejoin="round"';
    let body = '';
    if (e.soort === 'lijn') {
      const L = Math.max(sw * 3.2, 4), y = H / 2, cap = e.uiteinde === 'recht' ? 'butt' : 'round';
      const a2 = e.pijl === 'eind' || e.pijl === 'beide', a1 = e.pijl === 'beide';
      const x1 = i + (a1 ? L * .8 : 0), x2 = W - i - (a2 ? L * .8 : 0);
      body = '<path d="M' + x1 + ' ' + y + 'H' + x2 + '" class="ix-s" pathLength="1" style="fill:none;stroke:' + col(e.rand, 'var(--gfg)') + ';stroke-width:' + sw + '" stroke-linecap="' + cap + '"' + dashOf(e, sw) + '/>';
      const head = (x, d) => '<path class="ix-s" pathLength="1" d="M' + x + ' ' + y + 'L' + (x - d * L) + ' ' + (y - L * .62) + 'L' + (x - d * L) + ' ' + (y + L * .62) + 'Z" style="fill:' + col(e.rand, 'var(--gfg)') + ';stroke:' + col(e.rand, 'var(--gfg)') + ';stroke-width:' + (sw * .5) + '" stroke-linejoin="round"/>';
      if (a2) body += head(W - i, 1);
      if (a1) body += head(i, -1);
    } else {
      const v = e.vorm || 'rechthoek';
      if (v === 'ellips') body = '<ellipse cx="' + W / 2 + '" cy="' + H / 2 + '" rx="' + Math.max(.1, W / 2 - i) + '" ry="' + Math.max(.1, H / 2 - i) + '"' + common + '/>';
      else if (v === 'driehoek') body = '<polygon points="' + (W / 2) + ',' + i + ' ' + (W - i) + ',' + (H - i) + ' ' + i + ',' + (H - i) + '"' + common + '/>';
      else if (v === 'ster') body = '<polygon points="' + polyPts(+e.hoeken || 5, W, H, i, true) + '"' + common + '/>';
      else if (v === 'zeshoek') body = '<polygon points="' + polyPts(6, W, H, i) + '"' + common + '/>';
      else if (v === 'veelhoek') body = '<polygon points="' + polyPts(Math.max(3, Math.min(12, +e.hoeken || 5)), W, H, i) + '"' + common + '/>';
      else if (v === 'ballon') {
        const bh = H * .78, r = Math.min(W, bh) * .18;
        body = '<path d="M' + (i + r) + ' ' + i + 'H' + (W - i - r) + 'Q' + (W - i) + ' ' + i + ' ' + (W - i) + ' ' + (i + r) + 'V' + (bh - r) + 'Q' + (W - i) + ' ' + bh + ' ' + (W - i - r) + ' ' + bh +
          'H' + (W * .38) + 'L' + (W * .16) + ' ' + (H - i) + 'L' + (W * .2) + ' ' + bh + 'H' + (i + r) + 'Q' + i + ' ' + bh + ' ' + i + ' ' + (bh - r) + 'V' + (i + r) + 'Q' + i + ' ' + i + ' ' + (i + r) + ' ' + i + 'Z"' + common + '/>';
      } else {
        const r = v === 'afgerond' ? Math.min(W, H) * (e.radius != null ? +e.radius : 18) / 100 : (+e.radius || 0) * Math.min(W, H) / 100;
        body = '<rect x="' + i + '" y="' + i + '" width="' + Math.max(.1, W - sw) + '" height="' + Math.max(.1, H - sw) + '" rx="' + r + '"' + common + '/>';
      }
    }
    return '<svg viewBox="0 0 ' + W + ' ' + H + '" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg">' + body + '</svg>';
  }

  // Opgemaakte tekst opschonen: alleen opmaak, geen scripts of links
  const OK_TAGS = { B: 1, STRONG: 1, I: 1, EM: 1, U: 1, S: 1, STRIKE: 1, BR: 1, DIV: 1, P: 1, UL: 1, OL: 1, LI: 1, SPAN: 1, MARK: 1, FONT: 1 };
  IX.cleanHtml = function (html) {
    const box = document.createElement('div'); box.innerHTML = String(html || '');
    const walk = n => {
      [...n.childNodes].forEach(c => {
        if (c.nodeType === 3) return;
        if (c.nodeType !== 1 || !OK_TAGS[c.tagName]) { if (c.nodeType === 1 && !/^(SCRIPT|STYLE|IFRAME|OBJECT|EMBED)$/.test(c.tagName)) { walk(c); c.replaceWith(...c.childNodes); } else c.remove(); return; }
        // Kleur en markering bewaren, de rest weg
        let color = c.style ? c.style.color : '', bg = c.style ? c.style.backgroundColor : '', m = c.style ? c.style.getPropertyValue('--m') : '';
        const fw = c.style ? c.style.fontWeight : '', fs = c.style ? c.style.fontStyle : '';
        if (c.tagName === 'FONT') color = c.getAttribute('color') || color;
        [...c.attributes].forEach(a => c.removeAttribute(a.name));
        let out = c;
        if (c.tagName === 'FONT') { out = document.createElement('span'); out.append(...c.childNodes); c.replaceWith(out); }
        if (bg && bg !== 'transparent' && !/rgba\(0, 0, 0, 0\)/.test(bg)) { const mk = document.createElement('mark'); mk.append(...out.childNodes); out.append(mk); mk.style.setProperty('--m', bg); }
        if (m && out.tagName === 'MARK') out.style.setProperty('--m', m);
        if (color) out.style.color = color;
        if (fw && /^(normal|bold|[1-9]00)$/.test(fw)) out.style.fontWeight = fw;
        if (fs === 'normal' || fs === 'italic') out.style.fontStyle = fs;
        walk(out);
      });
    };
    walk(box);
    return box.innerHTML;
  };
  // Tekst in woorden of letters knippen voor de tekstanimatie
  function splitText(node, mode) {
    let i = 0;
    const walk = n => [...n.childNodes].forEach(c => {
      if (c.nodeType === 1) return walk(c);
      if (c.nodeType !== 3 || !c.textContent) return;
      const parts = mode === 'woord' || mode === 'regel' ? c.textContent.split(/(\s+)/) : [...c.textContent];
      const frag = document.createDocumentFragment();
      parts.forEach(p => {
        if (!p) return;
        if (/^\s+$/.test(p)) { frag.append(document.createTextNode(p)); return; }
        const w = document.createElement('span'); w.className = 'ix-w'; w.textContent = p; w.style.setProperty('--i', i++); frag.append(w);
      });
      c.replaceWith(frag);
    });
    walk(node);
  }

  const IN = { vervagen: 'ixInFade', omhoog: 'ixInUp', omlaag: 'ixInDown', links: 'ixInL', rechts: 'ixInR', zoom: 'ixInZoom', pop: 'ixInPop', vegen: 'ixInWipe' };
  const OUT = { vervagen: 'ixOutFade', weg: 'ixOutAway', zoom: 'ixOutZoom' };
  const EMPH = { pulseren: ['ixPulse', 1.6, 'ease-in-out'], zweven: ['ixFloat', 3, 'ease-in-out'], draaien: ['ixSpin', 8, 'linear'], schommelen: ['ixSwing', 2.4, 'ease-in-out'] };
  const num = (v, d) => v === '' || v == null || isNaN(+v) ? d : +v;

  IX.buildElement = function (e) {
    const A = e.anim || {};
    const el = h('div', 'ix-el'); el.dataset.id = e.id || '';
    el.style.left = num(e.x, 10) + '%'; el.style.top = num(e.y, 10) + '%'; el.style.width = num(e.w, 30) + '%'; el.style.height = num(e.h, 10) + '%';
    const em = h('div', 'ix-em'), ec = h('div', 'ix-ec');
    const tf = [];
    if (+e.draai) tf.push('rotate(' + (+e.draai) + 'deg)');
    if (e.spiegelH) tf.push('scaleX(-1)');
    if (e.spiegelV) tf.push('scaleY(-1)');
    if (tf.length) ec.style.transform = tf.join(' ');
    if (e.dekking != null && e.dekking !== '' && +e.dekking < 100) ec.style.opacity = Math.max(0, +e.dekking) / 100;
    const svgKind = e.soort === 'vorm' || e.soort === 'lijn' || e.soort === 'icoon';
    if (e.soort === 'vorm' || e.soort === 'lijn') ec.innerHTML = shapeSvg(e);
    else if (e.soort === 'icoon') {
      const sw = num(e.dikte, 1.8);
      ec.innerHTML = '<svg viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><g class="ix-s" pathLength="1" style="fill:none;stroke:' + col(e.rand, 'var(--gbar)') + ';stroke-width:' + sw + '" stroke-linecap="round" stroke-linejoin="round">' + (IX.icons[e.icoon] || IX.icons.ster) + '</g></svg>';
      ec.querySelectorAll('path,circle,rect').forEach(p => { p.setAttribute('pathLength', '1'); p.classList.add('ix-s'); });
      const g = ec.querySelector('g'); g.classList.remove('ix-s'); g.removeAttribute('pathLength');
    } else if (e.soort === 'beeld') {
      ec.classList.add('ix-img'); if (e.passend === 'passend') ec.classList.add('ix-contain');
      if (e.bestand) ec.appendChild(media(e.bestand, ''));
      if (+e.radius) ec.style.borderRadius = (+e.radius) + 'cqh';
      ec.querySelectorAll('img').forEach(i => i.classList.remove('ix-kb'));
    } else if (e.soort === 'qr') {
      ec.classList.add('ix-qrc'); ec.innerHTML = QR.svg(e.link || 'https://www.intermix.nl') || '';
    } else {
      ec.classList.add('ix-t');
      if (e.lettertype === 'kop') ec.classList.add('ix-kopf');
      ec.style.fontSize = num(e.grootte, 5) + 'cqh';
      if (e.kleur) ec.style.color = col(e.kleur);
      if (e.uitlijnen) ec.style.textAlign = { links: 'left', midden: 'center', rechts: 'right', uitvullen: 'justify' }[e.uitlijnen] || 'left';
      if (e.regel) ec.style.lineHeight = e.regel;
      if (e.spatie) ec.style.letterSpacing = (+e.spatie) + 'em';
      if (e.hoofdletters) ec.style.textTransform = 'uppercase';
      if (e.schaduw) ec.style.textShadow = '0 .06em .35em rgba(0,0,0,.55)';
      if (e.paneel && e.paneel !== 'geen') {
        ec.classList.add('ix-panel');
        ec.style.background = 'color-mix(in srgb, ' + col(e.paneel, 'var(--g)') + ' ' + num(e.paneelDekking, 80) + '%, transparent)';
      }
      ec.innerHTML = IX.cleanHtml(e.html != null ? e.html : 'Tekst');
      if (A.tekst && !IX.editMode) {
        splitText(ec, A.tekst);
        ec.classList.add('ix-tsplit'); if (A.tekst === 'typ') ec.classList.add('ix-typ');
        if (A.tekst === 'regel') ec.dataset.lines = '1';
        ec.style.setProperty('--tb', num(A.inVertraging, 0) + 's');
        ec.style.setProperty('--ts', ({ woord: .09, letter: .035, typ: .055, regel: .3 })[A.tekst] + 's');
      }
      if (ec.querySelector('mark') && A.markeer !== 'vast') { ec.classList.add('ix-hlanim'); ec.style.setProperty('--md', (num(A.inVertraging, 0) + .6) + 's'); }
    }
    // Animaties: binnenkomst en vertrek op het element, nadruk op de laag daarbinnen
    const inD = num(A.inDuur, .8), inV = num(A.inVertraging, 0), anims = [];
    if (A.in === 'tekenen' && svgKind) {
      ec.classList.add('ix-draw'); ec.style.setProperty('--dd', Math.max(inD, .4) + 's'); ec.style.setProperty('--dl', inV + 's');
    } else if (A.in && IN[A.in] || (A.in === 'tekenen')) {
      anims.push((IN[A.in] || 'ixInFade') + ' ' + inD + 's ' + (A.in === 'pop' ? 'linear' : 'cubic-bezier(.2,.7,.2,1)') + ' ' + inV + 's both');
      el.classList.add('ix-hasin');
    }
    if (A.uit && OUT[A.uit]) { const d = num(A.uitDuur, .6); anims.push(OUT[A.uit] + ' ' + d + 's ease-in calc(var(--dur, 12s) - ' + (d + .35) + 's) forwards'); }
    if (anims.length) el.style.setProperty('--anim', anims.join(', '));
    if (A.nadruk && EMPH[A.nadruk]) {
      const [k, d, ease] = EMPH[A.nadruk];
      em.style.setProperty('--emph', k + ' ' + d + 's ' + ease + ' ' + (inV + (A.in ? inD : 0)) + 's ' + (A.nadrukHerhaal === 'een' ? 1 : 'infinite'));
    }
    em.appendChild(ec); el.appendChild(em);
    return el;
  };

  IX.renderElements = function (el, s) {
    const list = (s._pp || s).elementen;
    el.querySelectorAll(':scope > .ix-els').forEach(x => x.remove());
    if (!Array.isArray(list) || !list.length) return;
    const layer = h('div', 'ix-els');
    list.forEach(e => {
      if (e.verborgen && !IX.showHidden) return;
      let n; try { n = IX.buildElement(e); } catch (er) { console.error(er); return; }
      if (e.verborgen) n.classList.add('ix-ghost');
      layer.appendChild(n);
    });
    el.appendChild(layer);
  };

  // Onderdelen van het sjabloon (titel, tekst, foto, logo) vinden, om ze te verschuiven of te bewerken
  const NOT_PARTS = /^(type|map|palet|uitvoering|achtergrondFoto|logoPlek|logoMaat|overgang|snelheid|accent|kleur|passend|bron|feed|leeg|ics|link|weergave|url|van|tot|vanTijd|totTijd|aan|id|datum|tijd|ruimte)$/;
  IX.parts = function (el, s) {
    const o = s._pp || s, out = [], used = new Set();
    const isFile = v => /\.(jpe?g|png|webp|gif|mp4|webm)$/i.test(v);
    const tops = n => { while (n.parentElement && n.parentElement !== el) n = n.parentElement; return n; };
    const leaves = [...el.querySelectorAll('*')].filter(n => !n.closest('.ix-els, .ix-bgown, .ix-foot') && !n.children.length && n.textContent.trim());
    Object.keys(o).forEach(k => {
      const v = o[k];
      if (NOT_PARTS.test(k) || typeof v !== 'string' || !v.trim() || v.length > 400) return;
      if (isFile(v)) {
        const m = [...el.querySelectorAll('img, video')].find(n => { if (n.closest('.ix-els, .ix-bgown')) return false; try { return decodeURIComponent((n.getAttribute('src') || '').split('/').pop()) === v; } catch (e) { return false; } });
        if (m) { const t = tops(m); if (!used.has(t) && t !== el) { used.add(t); out.push({ key: k, node: t, kind: 'foto' }); } }
        return;
      }
      const n = leaves.find(x => !used.has(x) && x.textContent.trim() === v.trim());
      if (n) { used.add(n); out.push({ key: k, node: n, kind: 'tekst' }); }
    });
    const lg = el.querySelector('img.ix-logo');
    if (lg && !lg.closest('.ix-els')) out.push({ key: '_logo', node: lg, kind: 'logo' });
    return out;
  };
  IX.applyParts = function (el, s) {
    const D = (s._pp || s).delen; if (!D) return;
    IX.parts(el, s).forEach(p => {
      const d = D[p.key]; if (!d) return;
      if (d.x || d.y) p.node.style.translate = (+d.x || 0) + 'cqw ' + (+d.y || 0) + 'cqh';
      if (d.s && +d.s !== 1) p.node.style.scale = d.s;
      if (d.verborgen) p.node.style.visibility = IX.showHidden ? '' : 'hidden';
    });
  };
  // Na het plaatsen: woorden per regel nummeren (regel-animatie heeft de opmaak nodig)
  IX.afterAppend = function (el) {
    el.querySelectorAll('.ix-ec[data-lines]').forEach(ec => {
      let line = -1, last = null;
      ec.querySelectorAll('.ix-w').forEach(w => { const t = w.offsetTop; if (last === null || Math.abs(t - last) > 2) { line++; last = t; } w.style.setProperty('--i', line); });
    });
  };

  // Eigen ontwerp: een lege dia met alleen de ondergrond; alles staat in de elementen
  T.ontwerp = function (s) { return { el: h('div', 'ix-slide ix-ontwerp'), seconds: s.seconden || 12 }; };

  // ---------- Het hele scherm ----------
  // Bouwt het scherm op: een vlak voor de dia's, eventueel een klok in een hoek en een nieuwsregel onderin.
  // cfg = doc.scherm: { hoek: { soort, plek }, lichtkrant: { aan, berichten, nieuws, snelheid, label } }.
  // Geeft het vlak terug waarop IX.play de dia's afspeelt.
  IX.screen = function (outer, cfg) {
    cfg = cfg || {};
    outer.querySelectorAll(':scope > .ix-area, :scope > .ix-corner, :scope > .ix-ticker').forEach(e => { if (e._stop) e._stop(); e.remove(); });
    outer.classList.add('ix-stage');
    outer.classList.remove('ix-hastick');
    const area = h('div', 'ix-area ix-stage'); outer.appendChild(area);

    const K = cfg.lichtkrant || {};
    if (K.aan) {
      const items = (Array.isArray(K.berichten) ? K.berichten : String(K.berichten || '').split('\n')).map(t => String(t).trim()).filter(Boolean);
      if (K.nieuws) (window.NEWS || []).slice(0, 8).forEach(n => { if (n && n.titel) items.push(n.titel); });
      if (!items.length && IX.editing) items.push(K.nieuws ? 'Hier komen de koppen van het nieuws, zodra de tv ze heeft opgehaald' : 'Typ een bericht voor de nieuwsregel');
      if (items.length) {
        outer.classList.add('ix-hastick');
        const t = h('div', 'ix-ticker');
        t.setAttribute('role', 'marquee'); t.setAttribute('aria-label', 'Nieuwsregel');
        if (K.label) t.appendChild(txt('div', 'ix-tlabel', K.label));
        const view = h('div', 'ix-tview'), track = h('div', 'ix-track');
        for (let k = 0; k < 2; k++) items.forEach(x => track.appendChild(txt('span', '', x)));
        view.appendChild(track); t.appendChild(view); outer.appendChild(t);
        // Snelheid in schermhoogtes per seconde, zodat het op elk scherm even rustig loopt
        const v = { langzaam: 6, normaal: 9, snel: 13 }[K.snelheid] || 9;
        const fit = () => {
          const unit = Math.min(outer.clientWidth, outer.clientHeight) / 100, half = track.scrollWidth / 2;
          if (unit > 0 && half > 0) track.style.setProperty('--tkd', Math.max(8, half / (unit * v)).toFixed(1) + 's');
        };
        fit(); if (document.fonts) document.fonts.ready.then(fit);
      }
    }

    const C = cfg.hoek || {};
    if (C.soort && C.soort !== 'geen') {
      const c = h('div', 'ix-corner ix-c-' + (/^(lb|rb|lo|ro)$/.test(C.plek) ? C.plek : 'rb'));
      c.setAttribute('aria-hidden', 'true');
      const draw = () => {
        const d = new Date(), parts = [];
        const time = d.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' });
        const date = d.toLocaleDateString('nl-NL', { weekday: 'short', day: 'numeric', month: 'short' }).replace(/\./g, '');
        if (C.soort === 'datum') parts.push(date);
        else if (C.soort === 'klokdatum') parts.push(date, time);
        else if (C.soort === 'klokweer') {
          const w = IX.weather(window.WEATHER);
          if (w) parts.push(IX.icon(w.i) + '<span>' + w.temp + '°</span>');
          parts.push(time);
        } else parts.push(time);
        c.innerHTML = parts.map(p => p.charAt(0) === '<' ? p : '<span>' + p.replace(/</g, '&lt;') + '</span>').join('<i class="ix-sep"></i>');
      };
      draw();
      const iv = setInterval(() => { if (!c.isConnected) clearInterval(iv); else draw(); }, 10000);
      c._stop = () => clearInterval(iv);
      outer.appendChild(c);
    }
    return area;
  };

  // ---------- Afspelen ----------
  function shrink(n) {
    // lange namen/titels kleiner tot alles past
    let size = parseFloat(getComputedStyle(n).fontSize);
    const max = () => size * 3.3;
    let guard = 60;
    while (guard-- > 0 && size > 12 && (n.scrollWidth > n.clientWidth + 1 || n.offsetHeight > max())) { size *= 0.95; n.style.fontSize = size + 'px'; }
  }
  // Een gebouwde dia stijl geven en op het podium zetten (nog onzichtbaar)
  IX.prepareSlide = function (stage, s, r) {
    const el = r.el;
    IX.applyStyle(el, s);
    el.style.setProperty('--dur', (r.seconds || 12) + 's');
    if (r.seconds) el.appendChild(h('div', 'ix-progress'));
    stage.appendChild(el);
    if (r.fit) shrink(r.fit);
    const title = el.querySelector('.ix-title'); if (title) shrink(title);
    IX.afterAppend(el);
  };
  // Eén dia stilstaand tonen (de editor bij het ontwerpen): alles staat meteen op zijn eindplek
  IX.render = function (stage, s, opts) {
    opts = opts || {};
    stage.classList.add('ix-stage');
    stage.querySelectorAll(':scope > .ix-slide').forEach(e => e.remove());
    const make = T[s.type] || T.media;
    let r; try { r = make(s); } catch (e) { console.error(e); return null; }
    if (!r) return null;
    if (opts.still) r.el.classList.add('ix-static');
    IX.prepareSlide(stage, s, r);
    r.el.style.transition = 'none'; r.el.classList.add('on');
    if (r.video) { r.video.loop = true; r.video.play().catch(() => {}); }
    return r.el;
  };

  // Speelt een lijst dia's af op een podium. Geeft een stop-functie terug.
  IX.play = function (stage, slides, opts) {
    opts = opts || {};
    let i = -1, cur = null, timer = null, stopped = false;
    stage.classList.add('ix-stage');
    const vis = opts.visible || (() => true);
    let skips = 0, hold = false, holdTimer = null;
    // De volgende dia van tevoren klaarzetten als het een live webpagina is: die laadt dan onzichtbaar,
    // en staat er meteen als hij aan de beurt is
    let pre = null, preTimer = null;
    function drop() { clearTimeout(preTimer); if (pre) { pre.r.el.remove(); pre = null; } }
    function prepare(s, r) { IX.prepareSlide(stage, s, r); }
    function preload() {
      if (stopped || pre || !slides.length) return;
      let k = i, found = -1;
      for (let n = 0; n < slides.length; n++) { k = (k + 1) % slides.length; if (vis(slides[k])) { found = k; break; } }
      if (found < 0 || found === i || (opts.reshuffle && found <= i)) return;   // einde van de ronde bij door elkaar: volgende onbekend
      const s = slides[found];
      if (s.type !== 'webpagina' || s.weergave === 'beeld' || location.protocol !== 'file:') return;
      let r; try { r = T.webpagina(s); } catch (e) { return; }
      if (!r) return;
      prepare(s, r); pre = { s, r };
    }
    function next(dir) {
      if (stopped || !slides.length) return;
      dir = dir === -1 ? -1 : 1;
      clearTimeout(timer);
      // Einde van de ronde en de mappen spelen door elkaar: nieuwe volgorde
      if (dir === 1 && opts.reshuffle && i >= 0 && !slides.slice(i + 1).some(vis)) {
        const fresh = opts.reshuffle(slides[i]);
        if (fresh && fresh.length) { slides = fresh; i = -1; }
      }
      // volgende (of vorige) dia die nu zichtbaar is
      let k = i < 0 && dir < 0 ? 0 : i, found = -1;
      for (let n = 0; n < slides.length; n++) { k = (k + dir + slides.length) % slides.length; if (vis(slides[k])) { found = k; break; } }
      if (found < 0) {
        if (opts.fallback && opts.fallback.length && !opts._fb) { stopped = true; const fb = IX.play(stage, opts.fallback, { _fb: true }); setTimeout(() => { fb.stop(); stopped = false; i = -1; next(); }, 60000); return; }
        timer = setTimeout(next, 30000); return;
      }
      i = found;
      const s = slides[i];
      let r;
      if (pre && pre.s === s) { r = pre.r; pre = null; clearTimeout(preTimer); }
      else {
        drop();
        const make = T[s.type] || T.media;
        try { r = make(s); } catch (e) { console.error(e); timer = setTimeout(next, 1000); return; }
        if (!r) { if (++skips > slides.length) { skips = 0; timer = setTimeout(next, 30000); } else timer = setTimeout(() => next(dir), 0); return; }
        prepare(s, r);
      }
      skips = 0;
      const el = r.el;
      // Overgang van deze dia; de vorige dia gaat er op dezelfde manier uit
      const tr = cur ? IX.transitionOf(s, opts.transition) : { name: 'vervagen', secs: .9 };
      el.style.transition = 'none'; IX.setTransition(el, tr);
      el.getBoundingClientRect(); el.style.transition = '';
      setTimeout(() => { el.classList.add('on'); if (el._shown) el._shown(); }, 30);
      clearTimeout(preTimer); preTimer = setTimeout(preload, 2500);
      const old = cur; cur = el;
      if (old) {
        IX.setTransition(old, tr);
        old.classList.add('out'); old.classList.remove('on');
        setTimeout(() => old.remove(), Math.max(1400, tr.secs * 1000 + 500));
      }
      if (opts.onSlide) opts.onSlide(i, s);
      const auto = !opts.manual && !hold;
      if (r.video) {
        const v = r.video;
        if (slides.filter(vis).length === 1 || !auto || (s._pp || s).blijven === true) v.loop = true; else v.onended = () => next();
        v.onerror = () => { timer = setTimeout(next, 2000); };
        v.play().catch(() => { v.muted = true; v.play().catch(() => {}); });
        let last = -1; // waakhond: vastgelopen video overslaan of herstarten
        const dog = setInterval(() => {
          if (cur !== el || stopped) return clearInterval(dog);
          if (v.currentTime === last && !v.paused) { clearInterval(dog); v.loop ? (v.currentTime = 0, v.play()) : next(); }
          last = v.currentTime;
        }, 15000);
      } else if (auto && (s._pp || s).blijven === true) {
        // Blijft staan: niet vanzelf verder. Wel elke 30 s kijken of hij nog in beeld hoort (periode voorbij, uitgezet)
        const watch = () => { if (stopped || cur !== el) return; if (!vis(s)) next(); else timer = setTimeout(watch, 30000); };
        timer = setTimeout(watch, 30000);
      } else if (auto && (slides.filter(vis).length > 1 || opts.loopSingle)) {
        timer = setTimeout(() => next(), r.seconds * 1000);
      }
    }
    next();
    return {
      stop() { stopped = true; clearTimeout(timer); clearTimeout(holdTimer); clearTimeout(preTimer); pre = null; stage.querySelectorAll('.ix-slide').forEach(e => e.remove()); },
      next() { next(); },
      // Met de hand bladeren (pijltjes of presenter). Daarna 2 minuten niet vanzelf verder, tenzij presenteren.
      step(dir) {
        if (stopped) return;
        if (!opts.manual) { hold = true; clearTimeout(holdTimer); holdTimer = setTimeout(() => { hold = false; next(); }, 120000); }
        next(dir);
      }
    };
  };
})();
