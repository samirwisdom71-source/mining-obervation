const maps = new Map();
const pickers = new Map();

export function initMap(elementId, lat, lng, zoom) {
  const el = document.getElementById(elementId);
  if (!el || typeof window.L === 'undefined') {
    console.info('[portal] Leaflet not loaded — add leaflet.js for map modules.');
    el && (el.innerHTML = '<div class="portal-map-placeholder">Leaflet scaffold</div>');
    return;
  }
  dispose(elementId);
  const map = window.L.map(el).setView([lat, lng], zoom || 10);
  window.L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    attribution: '&copy; OpenStreetMap'
  }).addTo(map);
  maps.set(elementId, map);
}

export function setMarker(elementId, lat, lng, popup) {
  const map = maps.get(elementId);
  if (!map || typeof window.L === 'undefined') return;
  const m = window.L.marker([lat, lng]).addTo(map);
  if (popup) m.bindPopup(popup);
}

export function dispose(elementId) {
  const m = maps.get(elementId);
  if (m) {
    m.remove();
    maps.delete(elementId);
  }
  const p = pickers.get(elementId);
  if (p?.map) {
    p.map.remove();
    pickers.delete(elementId);
  }
}

export function initPicker(elementId, lat, lng, zoom, dotNetRef) {
  const el = document.getElementById(elementId);
  if (!el || typeof window.L === 'undefined') {
    el && (el.innerHTML = '<div class="portal-map-placeholder">Leaflet picker — load leaflet.js</div>');
    return;
  }
  dispose(elementId);
  const map = window.L.map(el).setView([lat, lng], zoom || 10);
  window.L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    attribution: '&copy; OpenStreetMap'
  }).addTo(map);
  let marker = window.L.marker([lat, lng]).addTo(map);
  map.on('click', (e) => {
    if (marker) map.removeLayer(marker);
    marker = window.L.marker(e.latlng).addTo(map);
    dotNetRef.invokeMethodAsync('OnMapClick', e.latlng.lat, e.latlng.lng);
  });
  pickers.set(elementId, { map, getMarker: () => marker, setMarker: (m) => { marker = m; } });
}

export function setPickerMarker(elementId, lat, lng) {
  const p = pickers.get(elementId);
  if (!p?.map || typeof window.L === 'undefined') return;
  if (p.getMarker()) p.map.removeLayer(p.getMarker());
  const m = window.L.marker([lat, lng]).addTo(p.map);
  p.setMarker(m);
  p.map.setView([lat, lng], p.map.getZoom());
}
