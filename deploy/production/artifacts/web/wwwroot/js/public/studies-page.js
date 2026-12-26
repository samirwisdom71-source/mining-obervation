(function () {
  var grid = document.getElementById("fmo-studies-grid");
  if (!grid) return;

  var currentPage = parseInt(grid.getAttribute("data-current-page") || "1", 10);
  var totalPages = parseInt(grid.getAttribute("data-total-pages") || "0", 10);
  var totalRecords = parseInt(grid.getAttribute("data-total-records") || "0", 10);
  var pageSize = parseInt(grid.getAttribute("data-page-size") || "8", 10);
  var searchQuery = grid.getAttribute("data-search") || "";
  var loadUrl = grid.getAttribute("data-load-url") || "";
  var statusEl = document.getElementById("fmo-studies-load-status");
  var loading = false;
  var initialCount = grid.querySelectorAll(".fmo-study-card").length;
  var maxPagesToAutoload = initialCount >= 8 ? 0 : 1;

  if (totalPages < 1 && totalRecords > 0) {
    totalPages = Math.max(1, Math.ceil(totalRecords / Math.max(1, pageSize)));
  }

  function resolveCulture() {
    var htmlLang = (document.documentElement.lang || "").toLowerCase();
    if (htmlLang.indexOf("ar") === 0) return "ar";
    if (htmlLang.indexOf("en") === 0) return "en";
    var match = document.cookie.match(/(?:^|;\s*)\.AspNetCore\.Culture=([^;]+)/);
    if (match) {
      var decoded = decodeURIComponent(match[1]);
      if (decoded.indexOf("ar") >= 0) return "ar";
      if (decoded.indexOf("en") >= 0) return "en";
    }
    return "ar";
  }

  function resolveAcceptLanguage(culture) {
    return culture === "en" ? "en-US,en;q=0.9" : "ar,en;q=0.8";
  }

  function setStatus(visible) {
    if (!statusEl) return;
    statusEl.classList.toggle("d-none", !visible);
    if (visible) statusEl.textContent = "…";
  }

  function buildPageUrl(page) {
    var culture = resolveCulture();
    var params = new URLSearchParams();
    params.set("page", String(page));
    params.set("pageSize", String(pageSize));
    params.set("culture", culture);
    params.set("ui-culture", culture === "en" ? "en" : "ar");
    if (searchQuery) params.set("q", searchQuery);
    return loadUrl + "?" + params.toString();
  }

  function existingIds() {
    return new Set(
      Array.prototype.map.call(
        grid.querySelectorAll(".fmo-study-card[data-study-id]"),
        function (el) {
          return el.getAttribute("data-study-id");
        }
      )
    );
  }

  function appendCards(html) {
    var doc = new DOMParser().parseFromString(html, "text/html");
    var cards = doc.querySelectorAll("#fmo-studies-grid .fmo-study-card");
    var known = existingIds();
    var added = 0;
    cards.forEach(function (card) {
      var id = card.getAttribute("data-study-id");
      if (id && known.has(id)) return;
      grid.appendChild(card);
      if (id) known.add(id);
      added++;
    });
    return added;
  }

  function fetchPage(page) {
    var culture = resolveCulture();
    return fetch(buildPageUrl(page), {
      credentials: "same-origin",
      headers: { "Accept-Language": resolveAcceptLanguage(culture) }
    }).then(function (res) {
      if (!res.ok) throw new Error("load failed");
      return res.text();
    });
  }

  function loadNextPage() {
    if (loading || maxPagesToAutoload < 1) return Promise.resolve(0);
    if (currentPage >= maxPagesToAutoload) return Promise.resolve(0);
    if (totalPages > 0 && currentPage >= totalPages) return Promise.resolve(0);

    loading = true;
    setStatus(true);
    var nextPage = currentPage + 1;
    return fetchPage(nextPage)
      .then(function (html) {
        var added = appendCards(html);
        if (added > 0) {
          currentPage = nextPage;
          grid.setAttribute("data-current-page", String(currentPage));
        }
        return added;
      })
      .catch(function () {
        return 0;
      })
      .finally(function () {
        loading = false;
        setStatus(false);
      });
  }

  if (maxPagesToAutoload > 0) {
    loadNextPage().finally(setStatus.bind(null, false));
  }
})();
