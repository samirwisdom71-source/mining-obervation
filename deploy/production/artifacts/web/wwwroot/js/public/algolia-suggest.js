(function () {
  const input = document.querySelector('[data-algolia-enabled]');
  const hitsEl = document.getElementById('algolia-hits');
  if (!input || !hitsEl) return;

  const suggestUrl = input.dataset.suggestUrl || '/Public/Search/Suggest';
  let timer;

  input.addEventListener('input', () => {
    clearTimeout(timer);
    const q = input.value.trim();
    if (q.length < 2) {
      hitsEl.classList.add('d-none');
      hitsEl.innerHTML = '';
      return;
    }
    timer = setTimeout(async () => {
      try {
        const res = await fetch(`${suggestUrl}?q=${encodeURIComponent(q)}`);
        const items = await res.json();
        if (!items.length) {
          hitsEl.classList.add('d-none');
          return;
        }
        hitsEl.innerHTML = items.map(i =>
          `<a href="${i.url}" class="list-group-item list-group-item-action py-2">
            <div class="fw-semibold small">${i.title}</div>
            ${i.type ? `<div class="text-muted smaller">${i.type}</div>` : ''}
          </a>`).join('');
        hitsEl.classList.remove('d-none');
      } catch {
        hitsEl.classList.add('d-none');
      }
    }, 280);
  });

  document.addEventListener('click', (e) => {
    if (!hitsEl.contains(e.target) && e.target !== input) {
      hitsEl.classList.add('d-none');
    }
  });
})();
