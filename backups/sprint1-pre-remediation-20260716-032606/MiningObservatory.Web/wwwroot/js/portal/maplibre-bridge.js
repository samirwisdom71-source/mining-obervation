const maps = new Map();

export function initVectorMap(elementId, styleUrl, centerLng, centerLat, zoom) {
  const el = document.getElementById(elementId);
  if (!el || typeof window.maplibregl === 'undefined') {
    console.info('[portal] MapLibre not loaded — add maplibre-gl.js for vector maps.');
    el && (el.innerHTML = '<div class="portal-map-placeholder">MapLibre scaffold</div>');
    return;
  }
  dispose(elementId);
  const map = new window.maplibregl.Map({
    container: elementId,
    style: styleUrl || 'https://demotiles.maplibre.org/style.json',
    center: [centerLng, centerLat],
    zoom: zoom || 9
  });
  maps.set(elementId, map);
}

export function dispose(elementId) {
  const m = maps.get(elementId);
  if (m) {
    m.remove();
    maps.delete(elementId);
  }
}
