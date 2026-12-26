export function toggleSidebar(sidebarId, collapsed) {

  const el = document.getElementById(sidebarId);

  if (!el) return;

  el.classList.toggle('portal-sidebar-collapsed', collapsed);

  document.body.classList.toggle('portal-sidebar-collapsed', collapsed);

}



export function showLoading(message) {

  const overlay = document.getElementById('portal-global-loading');

  const msg = document.getElementById('portal-global-loading-msg');

  if (!overlay) return;

  if (msg && message) msg.textContent = message;

  overlay.classList.remove('d-none');

  overlay.setAttribute('aria-hidden', 'false');

}



export function hideLoading() {

  const overlay = document.getElementById('portal-global-loading');

  if (!overlay) return;

  overlay.classList.add('d-none');

  overlay.setAttribute('aria-hidden', 'true');

}



let shellInitialized = false;

let navLoadingBound = false;

let navGroupsBound = false;

let loadingSafetyTimer = null;



function normalizePath(path) {

  if (!path) return '/';

  const base = path.split('?')[0].split('#')[0];

  if (base.length > 1 && base.endsWith('/')) return base.slice(0, -1);

  return base || '/';

}



function navLinkMatches(path, href) {

  if (!href || href.startsWith('#')) return false;

  const target = normalizePath(href);

  const current = normalizePath(path);

  if (current === target) return true;

  if (target === '/portal/dashboard' || target === '/portal') {

    return current === '/portal/dashboard' || current === '/portal';

  }

  return current.startsWith(target + '/') || current === target;

}



function setGroupOpen(group, open) {

  const btn = group.querySelector('[data-portal-nav-group-toggle]');

  const sub = group.querySelector('.portal-nav-sublist');

  if (!btn || !sub) return;

  group.classList.toggle('portal-nav-group-expanded', open);

  sub.classList.toggle('portal-nav-sublist-collapsed', !open);

  btn.setAttribute('aria-expanded', open ? 'true' : 'false');

  btn.querySelector('.portal-nav-chevron')?.classList.toggle('expanded', open);

}



function syncActiveNavLinks() {

  const path = window.location.pathname + window.location.search;

  document.querySelectorAll('a[data-portal-nav]').forEach((link) => {

    const href = link.getAttribute('href');

    link.classList.toggle('active', navLinkMatches(path, href));

  });

}



export function syncPortalNavGroups() {

  syncActiveNavLinks();

  document.querySelectorAll('[data-portal-nav-group]').forEach((group) => {

    const hasActive = !!group.querySelector('.portal-nav-sublink.active');

    if (hasActive) {

      setGroupOpen(group, true);

    }

  });

}



function bindPortalNavGroups() {

  if (navGroupsBound) {

    syncPortalNavGroups();

    return;

  }

  navGroupsBound = true;



  document.addEventListener('click', (e) => {

    const btn = e.target.closest?.('[data-portal-nav-group-toggle]');

    if (!btn) return;

    const group = btn.closest('[data-portal-nav-group]');

    if (!group) return;

    e.preventDefault();

    setGroupOpen(group, !group.classList.contains('portal-nav-group-expanded'));

  });



  syncPortalNavGroups();

}



function scheduleLoadingSafetyHide() {

  if (loadingSafetyTimer) clearTimeout(loadingSafetyTimer);

  loadingSafetyTimer = setTimeout(() => {

    hideLoading();

    loadingSafetyTimer = null;

  }, 8000);

}



function bindPortalNavLoading() {

  if (navLoadingBound) return;

  navLoadingBound = true;



  document.addEventListener(

    'click',

    (e) => {

      const link = e.target.closest?.('a[data-portal-nav]');

      if (!link || e.defaultPrevented || e.button !== 0) return;

      if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;

      const href = link.getAttribute('href');

      if (!href || href.startsWith('#')) return;

      const msg = document.documentElement.lang?.startsWith('ar')

        ? 'جاري التحميل…'

        : 'Loading…';

      showLoading(msg);

      scheduleLoadingSafetyHide();

    },

    true

  );

}



function observeSidebar() {

  const sidebar = document.getElementById('portal-sidebar');

  if (!sidebar || sidebar.dataset.observed === '1') return;

  sidebar.dataset.observed = '1';

  const observer = new MutationObserver(() => {

    requestAnimationFrame(syncPortalNavGroups);

  });

  observer.observe(sidebar, { childList: true, subtree: true });

}



function bindPortalSidebarControls() {
  if (bindPortalSidebarControls.bound) return;
  bindPortalSidebarControls.bound = true;

  document.addEventListener('click', (e) => {
    const mobileToggle = e.target.closest?.('[data-portal-sidebar-toggle]');
    if (mobileToggle) {
      document.body.classList.toggle('portal-sidebar-mobile-open');
      return;
    }

    const collapseToggle = e.target.closest?.('[data-portal-sidebar-collapse]');
    if (collapseToggle) {
      const shell = document.querySelector('.portal-admin');
      if (!shell) return;
      const collapsed = shell.classList.toggle('portal-sidebar-collapsed');
      collapseToggle.setAttribute('aria-pressed', collapsed ? 'true' : 'false');
    }
  });
}

function bindBlazorNavigationHooks() {

  if (typeof Blazor === 'undefined' || !Blazor.addEventListener) return;



  Blazor.addEventListener('enhancednavigation', () => {

    hideLoading();

  });



  Blazor.addEventListener('enhancedload', () => {

    hideLoading();

    observeSidebar();

    syncPortalNavGroups();

  });

}



export function initShell() {

  hideLoading();

  bindPortalNavLoading();

  bindPortalNavGroups();

  observeSidebar();

  bindPortalSidebarControls();



  if (!shellInitialized) {

    shellInitialized = true;



    document.addEventListener('keydown', (e) => {

      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {

        e.preventDefault();

        window.location.href = '/portal/command-search';

      }

    });



    window.addEventListener('pageshow', () => {

      hideLoading();

      syncPortalNavGroups();

    });



    bindBlazorNavigationHooks();

  } else {

    syncPortalNavGroups();

  }

}



window.portalShell = { showLoading, hideLoading, initShell, syncPortalNavGroups };



if (document.readyState === 'loading') {

  document.addEventListener('DOMContentLoaded', initShell);

} else {

  initShell();

}

