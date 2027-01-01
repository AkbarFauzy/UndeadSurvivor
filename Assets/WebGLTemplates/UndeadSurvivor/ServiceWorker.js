// The game no longer uses a service worker. Browsers that played the 2024 version still have its worker,
// which keeps showing the old game. They fetch this file as its update, and it cleans up after itself.
const oldCaches = [
  "DefaultCompany-Rogue Like Vampire Survivor",
  "UnityCache_DefaultCompany_Rogue Like Vampire Survivor"
];

self.addEventListener("install", () => self.skipWaiting());

self.addEventListener("activate", (event) => {
  event.waitUntil((async () => {
    for (const name of await caches.keys()) {
      if (oldCaches.some((old) => name.startsWith(old))) await caches.delete(name);
    }
    await self.registration.unregister();
    for (const client of await self.clients.matchAll({ type: "window" })) client.navigate(client.url);
  })());
});
