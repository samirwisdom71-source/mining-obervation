export function previewImage(elementId, objectUrl) {
  const el = document.getElementById(elementId);
  if (!el) return;
  el.innerHTML = '';
  const img = document.createElement('img');
  img.src = objectUrl;
  img.className = 'img-fluid rounded portal-file-preview-img';
  img.alt = 'preview';
  el.appendChild(img);
}

export function revokeObjectUrl(objectUrl) {
  if (objectUrl) URL.revokeObjectURL(objectUrl);
}
