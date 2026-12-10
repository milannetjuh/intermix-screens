/* Intermix TV: dia-sjablonen in de huisstijl.
   Gedeeld door player.html (de tv) en editor.html (de voorvertoning in de editor).
   Alle maten zijn in cqw/cqh: procenten van het podium, zodat het op elke schermgrootte klopt. */
(function () {
  const IX = window.IX = {};

  // ---------- Stijl ----------
  const css = `
  @font-face { font-family: "Intermix Kop"; font-weight: 700; src: local("Code Pro Bold LC"), url("fonts/CodeProBoldLC.otf"); }
  @font-face { font-family: "Intermix Kop"; font-weight: 800; src: local("Code Pro Black LC"), url("fonts/CodeProBlackLC.otf"); }
  .ix-stage { position: relative; overflow: hidden; container-type: size; background: #06272E; }
  .ix-slide { position: absolute; inset: 0; opacity: 0; transition: opacity .9s cubic-bezier(.2,.7,.2,1);
              font-family: "Work Sans", "Segoe UI", Arial, sans-serif; font-weight: 300; color: #fff; overflow: hidden; }
  .ix-slide.on { opacity: 1; }
  .ix-slide.out { opacity: 0; transition-delay: .25s; }
  .ix-kop { font-family: "Intermix Kop", "Montserrat", "Segoe UI", Arial, sans-serif; font-weight: 700; line-height: 1; }

  /* Binnenkomst: elementen schuiven na elkaar omhoog in beeld */
  .ix-a { opacity: 0; transform: translateY(4cqh); }
  .ix-slide.on .ix-a { animation: ixUp 1s cubic-bezier(.2,.7,.2,1) forwards; animation-delay: calc(var(--d, 0) * .14s + .35s); }
  .ix-slide.out .ix-a { animation: ixOut .5s ease-in forwards; animation-delay: 0s; }
  @keyframes ixUp { to { opacity: 1; transform: none; } }
  @keyframes ixOut { from { opacity: 1; transform: none; } to { opacity: 0; transform: translateY(-2cqh); } }
  .ix-bar { height: .9cqh; width: 9cqw; border-radius: 1cqh; background: #FE931F; transform: scaleX(0); transform-origin: left; }
  .ix-slide.on .ix-bar { animation: ixGrow .9s cubic-bezier(.2,.7,.2,1) forwards; animation-delay: calc(var(--d, 0) * .14s + .5s); }
  @keyframes ixGrow { to { transform: scaleX(1); } }
  .ix-kb { animation: ixKb var(--dur, 12s) linear forwards; transform-origin: 60% 50%; }
  @keyframes ixKb { from { transform: scale(1.03); } to { transform: scale(1.14); } }
  .ix-progress { position: absolute; left: 0; bottom: 0; height: .5cqh; width: 100%; background: #00AEC7; transform: scaleX(0); transform-origin: left; opacity: .9; }
  .ix-slide.on .ix-progress { animation: ixGrowLin var(--dur, 12s) linear forwards; }
  @keyframes ixGrowLin { to { transform: scaleX(1); } }

  /* Balk onderin met logo, klok en weer */
  .ix-foot { position: absolute; left: 6cqw; right: 6cqw; bottom: 5cqh; display: flex; align-items: center; justify-content: space-between; }
  .ix-foot img { height: 4.6cqh; }
  .ix-foot .ix-now { display: flex; align-items: center; gap: 1.6cqw; font-size: 2.2cqw; font-weight: 400; }
  .ix-foot .ix-now svg { width: 3.2cqw; height: 3.2cqw; }
  .ix-light .ix-foot .ix-now { color: #06272E; }
  .ix-light .ix-foot .ix-now svg [fill="#fff"] { fill: #B9C7CA; }

  /* Nieuws */
  .ix-nieuws { background: #06272E; }
  .ix-nieuws .ix-photo { position: absolute; top: 0; bottom: 0; right: 0; width: 46%; overflow: hidden; }
  .ix-nieuws .ix-photo img { width: 100%; height: 100%; object-fit: cover; }
  .ix-nieuws .ix-photo::after { content: ""; position: absolute; inset: 0; background: linear-gradient(90deg, #06272E 0%, rgba(6,39,46,0) 22%); }
  .ix-nieuws .ix-body { position: absolute; left: 6cqw; top: 15cqh; width: 46cqw; }
  .ix-nieuws.ix-noimg .ix-body { width: 74cqw; }
  .ix-label { font-size: 2.3cqw; color: #00AEC7; }
  .ix-title { font-size: 5.6cqw; margin-top: 3cqh; }
  .ix-noimg .ix-title { font-size: 6.6cqw; }
  .ix-text { font-size: 2.2cqw; line-height: 1.45; margin-top: 4.5cqh; color: rgba(255,255,255,.88); white-space: pre-line; }
  .ix-nieuws .ix-bar { margin-top: 4.5cqh; }
  .ix-mark { position: absolute; right: -5cqw; bottom: -16cqh; height: 88cqh; opacity: .1; }

  /* Referentie */
  .ix-referentie { background: #fff; color: #06272E; }
  .ix-referentie .ix-body { position: absolute; left: 6cqw; top: 13cqh; width: 58cqw; }
  .ix-referentie.ix-noimg .ix-body { width: 80cqw; }
  .ix-quote-mark { font-size: 16cqw; line-height: .7; color: #00AEC7; height: 9cqw; }
  .ix-quote { font-size: 3.7cqw; line-height: 1.12; margin-top: 2cqh; color: #06272E; }
  .ix-who { margin-top: 5cqh; font-size: 2.2cqw; color: #333; }
  .ix-who b { font-weight: 600; color: #06272E; }
  .ix-who .ix-firm { color: #00AEC7; font-weight: 600; }
  .ix-referentie .ix-circle { position: absolute; right: 7cqw; top: 50%; width: 26cqw; height: 26cqw; margin-top: -15cqw; border-radius: 50%;
                               background: #F6F6F6; overflow: hidden; display: flex; align-items: center; justify-content: center; }
  .ix-referentie .ix-circle img { width: 100%; height: 100%; object-fit: cover; }
  .ix-referentie .ix-circle.ix-logo img { width: 70%; height: 70%; object-fit: contain; }
  .ix-referentie .ix-ring { position: absolute; right: 5cqw; top: 50%; width: 30cqw; height: 30cqw; margin-top: -17cqw; border-radius: 50%; border: .5cqw solid #00AEC7; opacity: .35; }

  /* Weer */
  .ix-weer { background: #265566; }
  .ix-weer .ix-body { position: absolute; left: 6cqw; top: 13cqh; right: 6cqw; }
  .ix-weer .ix-cur { display: flex; align-items: center; gap: 3cqw; margin-top: 5cqh; }
  .ix-weer .ix-cur svg { width: 15cqw; height: 15cqw; }
  .ix-weer .ix-temp { font-size: 13cqw; }
  .ix-weer .ix-desc { font-size: 3cqw; font-weight: 400; }
  .ix-weer .ix-wind { font-size: 2cqw; opacity: .8; margin-top: 1.5cqh; }
  .ix-weer .ix-days { display: flex; gap: 2cqw; margin-top: 6cqh; }
  .ix-weer .ix-day { background: #06272E; border-radius: 2cqw; padding: 2.4cqh 2cqw; width: 17cqw; display: flex; align-items: center; gap: 1.4cqw; }
  .ix-weer .ix-day svg { width: 5.4cqw; height: 5.4cqw; flex: none; }
  .ix-weer .ix-dn { font-size: 1.9cqw; font-weight: 600; }
  .ix-weer .ix-mm { font-size: 1.9cqw; margin-top: .6cqh; }
  .ix-weer .ix-mm span { opacity: .65; }
  .ix-weer .ix-credit { position: absolute; right: 6cqw; top: 6cqh; font-size: 1.1cqw; opacity: .55; }

  /* Afbeelding / video */
  .ix-media { background: #06272E; }
  .ix-media img, .ix-media video { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: contain; }
  .ix-media.ix-cover img, .ix-media.ix-cover video { object-fit: cover; }

  /* Welkom */
  .ix-welkom { background: #06272E; }
  .ix-welkom .ix-body { position: absolute; left: 8cqw; top: 50%; transform: translateY(-50%); width: 76cqw; }
  .ix-welkom .ix-hi { font-size: 4.4cqw; color: #00AEC7; }
  .ix-welkom .ix-name { font-size: 7.6cqw; font-weight: 800; margin-top: 2cqh; }
  .ix-welkom .ix-bar { margin-top: 5cqh; }
  .ix-welkom .ix-sub { font-size: 2.6cqw; margin-top: 4cqh; font-weight: 400; }
  .ix-welkom .ix-toplogo { position: absolute; left: 8cqw; top: 7cqh; height: 6.5cqh; }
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
    f.appendChild(img(IX.asset + (light ? 'logo-kleur.png' : 'logo-wit.png')));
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
    el.appendChild(b); el.appendChild(foot(false));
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
    const el = h('div', 'ix-slide ix-welkom');
    el.appendChild(img(IX.asset + 'icoon-wit.png', 'ix-mark'));
    el.appendChild(img(IX.asset + 'logo-wit.png', 'ix-toplogo'));
    const b = h('div', 'ix-body');
    b.appendChild(anim(txt('div', 'ix-kop ix-hi', 'Welkom,'), 0));
    const n = anim(txt('div', 'ix-kop ix-name', s.naam || ''), 1); b.appendChild(n);
    const bar = h('div', 'ix-bar'); bar.style.setProperty('--d', 2); b.appendChild(bar);
    b.appendChild(anim(txt('div', 'ix-sub', 'Fijn dat je er bent!'), 3));
    el.appendChild(b);
    return { el, seconds: s.seconden || 12, fit: n };
  };

  IX.types = {
    nieuws: 'Nieuws', referentie: 'Referentie', weer: 'Weer', media: 'Afbeelding of video'
  };

  // Is een dia vandaag zichtbaar?
  IX.visible = function (s) {
    if (s.aan === false) return false;
    const today = new Date(); today.setHours(0, 0, 0, 0);
    if (s.van && new Date(s.van + 'T00:00') > today) return false;
    if (s.tot && new Date(s.tot + 'T00:00') < today) return false;
    return true;
  };

  // ---------- Afspelen ----------
  // Speelt een lijst dia's af op een podium. Geeft een stop-functie terug.
  IX.play = function (stage, slides, opts) {
    opts = opts || {};
    let i = -1, cur = null, timer = null, stopped = false;
    stage.classList.add('ix-stage');
    function shrink(n) {
      // lange namen/titels kleiner tot alles past
      let size = parseFloat(getComputedStyle(n).fontSize);
      const max = () => size * 3.3;
      let guard = 60;
      while (guard-- > 0 && size > 12 && (n.scrollWidth > n.clientWidth + 1 || n.offsetHeight > max())) { size *= 0.95; n.style.fontSize = size + 'px'; }
    }
    function next() {
      if (stopped || !slides.length) return;
      clearTimeout(timer);
      i = (i + 1) % slides.length;
      const s = slides[i];
      const make = T[s.type] || T.media;
      let r;
      try { r = make(s); } catch (e) { console.error(e); timer = setTimeout(next, 1000); return; }
      const el = r.el;
      el.style.setProperty('--dur', (r.seconds || 12) + 's');
      if (r.seconds) el.appendChild(h('div', 'ix-progress'));
      stage.appendChild(el);
      if (r.fit) shrink(r.fit);
      const title = el.querySelector('.ix-title'); if (title) shrink(title);
      el.getBoundingClientRect();
      setTimeout(() => el.classList.add('on'), 30);
      const old = cur; cur = el;
      if (old) { old.classList.add('out'); old.classList.remove('on'); setTimeout(() => old.remove(), 1400); }
      if (opts.onSlide) opts.onSlide(i, s);
      if (r.video) {
        const v = r.video;
        if (slides.length === 1) v.loop = true; else v.onended = next;
        v.onerror = () => { timer = setTimeout(next, 2000); };
        v.play().catch(() => { v.muted = true; v.play().catch(() => {}); });
        let last = -1; // waakhond: vastgelopen video overslaan of herstarten
        const dog = setInterval(() => {
          if (cur !== el || stopped) return clearInterval(dog);
          if (v.currentTime === last && !v.paused) { clearInterval(dog); v.loop ? (v.currentTime = 0, v.play()) : next(); }
          last = v.currentTime;
        }, 15000);
      } else if (slides.length > 1 || opts.loopSingle) {
        timer = setTimeout(next, r.seconds * 1000);
      }
    }
    next();
    return {
      stop() { stopped = true; clearTimeout(timer); stage.querySelectorAll('.ix-slide').forEach(e => e.remove()); },
      next() { next(); }
    };
  };
})();
