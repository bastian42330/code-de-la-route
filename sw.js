// Garde l'application en mémoire pour l'utiliser sans connexion.
// Réponse immédiate depuis la copie, puis mise à jour en arrière-plan pour la prochaine ouverture.
const CACHE = 'code-route';
const FILES = ['code-de-la-route.html', 'manifest.webmanifest', 'icon-192.png'];
self.addEventListener('install', e => e.waitUntil(caches.open(CACHE).then(c => c.addAll(FILES)).then(() => self.skipWaiting())));
self.addEventListener('activate', e => e.waitUntil(self.clients.claim()));
self.addEventListener('fetch', e => {
  const url = new URL(e.request.url);
  if (e.request.method !== 'GET' || url.origin !== location.origin || !FILES.some(f => url.pathname.endsWith('/' + f))) return;
  const key = url.origin + url.pathname;
  const fresh = fetch(key, {cache: 'no-cache'}).then(async r => {
    if (r.ok) await (await caches.open(CACHE)).put(key, r.clone());
    return r;
  });
  e.respondWith(caches.match(key).then(hit => hit || fresh));
  e.waitUntil(fresh.catch(() => {}));
});
