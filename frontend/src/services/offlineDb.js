const DB_NAME = 'asistencia_lapalmira_db';
const DB_VERSION = 2;
const STORE_PENDING = 'pending_sync';
const STORE_CACHE = 'app_cache';

function openDb() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open(DB_NAME, DB_VERSION);
    request.onupgradeneeded = () => {
      const db = request.result;
      if (!db.objectStoreNames.contains(STORE_PENDING)) {
        db.createObjectStore(STORE_PENDING, { keyPath: 'operacionId' });
      }
      if (!db.objectStoreNames.contains(STORE_CACHE)) {
        db.createObjectStore(STORE_CACHE, { keyPath: 'key' });
      }
    };
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
  });
}

export async function addPendingSync(operation) {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_PENDING, 'readwrite');
    const store = tx.objectStore(STORE_PENDING);
    const request = store.getAll();
    request.onsuccess = () => {
      const superseded = request.result.filter((item) =>
        item.ownerId === operation.ownerId
        && item.entidad === operation.entidad
        && item.claveUnica === operation.claveUnica
      );
      superseded.forEach((item) => store.delete(item.operacionId));
      store.put({
        ...operation,
        syncStatus: 'Pendiente',
        intentos: 0,
        nextAttemptAt: null,
        savedAt: new Date().toISOString(),
      });
    };
    tx.oncomplete = resolve;
    tx.onerror = () => reject(tx.error);
    tx.onabort = () => reject(tx.error || new Error('No se pudo guardar el cambio pendiente.'));
  });
}

export async function getPendingSync() {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_PENDING, 'readonly');
    const request = tx.objectStore(STORE_PENDING).getAll();
    request.onsuccess = () => resolve(request.result || []);
    request.onerror = () => reject(request.error);
  });
}

export async function updatePendingSync(operacionId, changes) {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_PENDING, 'readwrite');
    const store = tx.objectStore(STORE_PENDING);
    const request = store.get(operacionId);
    request.onsuccess = () => {
      if (request.result) store.put({ ...request.result, ...changes });
    };
    tx.oncomplete = resolve;
    tx.onerror = () => reject(tx.error);
  });
}

export async function removePendingSync(operacionId) {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_PENDING, 'readwrite');
    tx.objectStore(STORE_PENDING).delete(operacionId);
    tx.oncomplete = resolve;
    tx.onerror = () => reject(tx.error);
  });
}

function cacheKey(usuarioId) {
  if (!usuarioId) throw new Error('No se puede acceder a la caché sin una cuenta identificada.');
  return `app-data-${usuarioId}`;
}

export async function saveCache(value, usuarioId) {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_CACHE, 'readwrite');
    tx.objectStore(STORE_CACHE).put({ key: cacheKey(usuarioId), value, savedAt: new Date().toISOString() });
    tx.oncomplete = resolve;
    tx.onerror = () => reject(tx.error);
  });
}

export async function loadCache(usuarioId) {
  const db = await openDb();
  return new Promise((resolve, reject) => {
    const tx = db.transaction(STORE_CACHE, 'readonly');
    const request = tx.objectStore(STORE_CACHE).get(cacheKey(usuarioId));
    request.onsuccess = () => resolve(request.result?.value || null);
    request.onerror = () => reject(request.error);
  });
}
