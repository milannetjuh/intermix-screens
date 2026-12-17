// Keeps the player running when the internet drops.
// - The page itself, playlist.json and zuil.json: network first, cached copy as fallback.
// - Media (video/images): cached the first time, then served from the cache.
const CACHE = 'intermix-iphone-v4';

self.addEventListener('install', (e) => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(['./', 'index.html', 'qr.js', 'zuil.json', 'fonts/Montserrat.ttf', 'logo-wit.png', 'logo-kleur.png', 'icoon-wit.png', 'logo-pimmix-wit.png', 'logo-ezmix-wit.png', 'logo-ijzersterk-wit.png', 'logo-ijzersterk-oranje.png', 'fotos/winkel-held.jpg', 'fotos/pimmix-held.jpg', 'fotos/ezmix-held.jpg', 'fotos/ijzersterk-held.jpg', 'fotos/pimmix-band.jpg', 'fotos/ezmix-band.jpg', 'fotos/ijzersterk-band.jpg'])).then(() => self.skipWaiting()));
});

self.addEventListener('activate', (e) => {
  e.waitUntil(
    caches.keys()
      .then(keys => Promise.all(keys.filter(k => k !== CACHE).map(k => caches.delete(k))))
      .then(() => self.clients.claim())
  );
});

const isMedia = (url) => /\.(mp4|webm|mov|m4v|jpe?g|png|webp|gif|ttf)$/i.test(url.pathname);

self.addEventListener('fetch', (e) => {
  const req = e.request;
  if (req.method !== 'GET') return;
  const url = new URL(req.url);
  if (url.origin !== location.origin) return;

  if (isMedia(url)) {
    e.respondWith(mediaFromCache(url));
    return;
  }

  // Page + JSON: try the network, fall back to the last good copy (JSON keyed without the ?t= query).
  const key = url.pathname.endsWith('.json') ? url.pathname : req;
  e.respondWith(
    // cache: 'no-cache' = altijd bij GitHub navragen of er een nieuwere versie is (anders tot 10 minuten de oude)
    fetch(req, { cache: 'no-cache' }).then(res => {
      if (res.ok) { const copy = res.clone(); caches.open(CACHE).then(c => c.put(key, copy)); }
      return res;
    }).catch(() => caches.match(key).then(r => r || Response.error()))
  );
});

// Video elements ask for byte ranges. We store the whole file once and answer
// every request (ranged or not) with the full file, which Chromium plays fine.
async function mediaFromCache(url) {
  const key = url.origin + url.pathname;
  const cache = await caches.open(CACHE);
  const hit = await cache.match(key);
  if (hit) return hit;
  try {
    const res = await fetch(key);
    if (res.ok && res.status === 200) await cache.put(key, res.clone());
    return res;
  } catch (err) {
    return Response.error();
  }
}
