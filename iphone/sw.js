// Keeps the player running when the internet drops.
// - The page itself and playlist.json: network first, cached copy as fallback.
// - Media (video/images): cached the first time, then served from the cache.
const CACHE = 'intermix-iphone-v1';

self.addEventListener('install', (e) => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(['./', 'index.html'])).then(() => self.skipWaiting()));
});

self.addEventListener('activate', (e) => {
  e.waitUntil(
    caches.keys()
      .then(keys => Promise.all(keys.filter(k => k !== CACHE).map(k => caches.delete(k))))
      .then(() => self.clients.claim())
  );
});

const isMedia = (url) => /\.(mp4|webm|mov|m4v|jpe?g|png|webp|gif)$/i.test(url.pathname);

self.addEventListener('fetch', (e) => {
  const req = e.request;
  if (req.method !== 'GET') return;
  const url = new URL(req.url);
  if (url.origin !== location.origin) return;

  if (isMedia(url)) {
    e.respondWith(mediaFromCache(url));
    return;
  }

  // Page + playlist: try the network, fall back to the last good copy.
  const key = url.pathname.endsWith('playlist.json') ? url.pathname : req;
  e.respondWith(
    fetch(req).then(res => {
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
