const observers = new Map();

export function observe(elementId, dotNetRef) {
  const el = document.getElementById(elementId);
  if (!el || typeof ResizeObserver === 'undefined') return;
  dispose(elementId);
  const ro = new ResizeObserver(() => dotNetRef.invokeMethodAsync('OnResize'));
  ro.observe(el);
  observers.set(elementId, ro);
}

export function dispose(elementId) {
  observers.get(elementId)?.disconnect();
  observers.delete(elementId);
}
