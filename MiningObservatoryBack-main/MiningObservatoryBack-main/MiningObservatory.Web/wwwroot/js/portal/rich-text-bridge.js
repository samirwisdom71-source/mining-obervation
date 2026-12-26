const editors = new Map();

export function init(elementId, initialHtml, isRtl) {
  const el = document.getElementById(elementId);
  if (!el) return;

  if (typeof window.Quill !== 'undefined') {
    dispose(elementId);
    const q = new window.Quill(el, {
      theme: 'snow',
      direction: isRtl ? 'rtl' : 'ltr'
    });
    if (initialHtml) q.root.innerHTML = initialHtml;
    editors.set(elementId, { type: 'quill', instance: q });
    return;
  }

  el.contentEditable = 'true';
  el.classList.add('portal-rte-fallback');
  el.innerHTML = initialHtml || '';
  el.setAttribute('dir', isRtl ? 'rtl' : 'ltr');
  editors.set(elementId, { type: 'fallback', instance: el });
}

export function getHtml(elementId) {
  const ed = editors.get(elementId);
  if (!ed) return '';
  if (ed.type === 'quill') return ed.instance.root.innerHTML;
  return ed.instance.innerHTML;
}

export function destroy(elementId) {
  const ed = editors.get(elementId);
  if (!ed) return;
  if (ed.type === 'quill') {
    ed.instance.disable();
    const parent = document.getElementById(elementId)?.parentElement;
    if (parent) parent.innerHTML = `<div id="${elementId}"></div>`;
  }
  editors.delete(elementId);
}
