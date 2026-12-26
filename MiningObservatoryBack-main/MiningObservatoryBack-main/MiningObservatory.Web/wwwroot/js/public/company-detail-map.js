(function () {
  "use strict";

  function init() {
    var el = document.getElementById("company-map");
    if (!el || typeof window.L === "undefined") return;

    var lat = parseFloat(el.getAttribute("data-lat") || "");
    var lng = parseFloat(el.getAttribute("data-lng") || "");
    if (!isFinite(lat) || !isFinite(lng) || (lat === 0 && lng === 0)) return;

    var map = window.L.map(el, {
      scrollWheelZoom: false,
      attributionControl: true
    }).setView([lat, lng], 12);

    window.L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
      maxZoom: 18,
      attribution: "&copy; OpenStreetMap"
    }).addTo(map);

    var title = el.getAttribute("data-title") || "";
    window.L.marker([lat, lng]).addTo(map).bindPopup(title);

    setTimeout(function () {
      map.invalidateSize();
    }, 100);
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})();
