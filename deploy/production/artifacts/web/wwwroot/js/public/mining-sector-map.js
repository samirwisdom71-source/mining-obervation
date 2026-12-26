/**
 * Reusable Fujairah mining-sector map (Leaflet).
 * Layers: mining sectors, quarries, factories. Does not invent coordinates.
 * Satellite/topo tiles only when configured via data attributes (no hardcoded keys).
 */
(function () {
  "use strict";

  var FUJAIRAH_CENTER = [25.276987, 56.34115];
  var FUJAIRAH_BOUNDS = [
    [24.95, 56.05],
    [25.65, 56.55]
  ];

  function readJson(id, fallback) {
    var el = document.getElementById(id);
    if (!el) return fallback;
    try {
      return JSON.parse(el.textContent.trim());
    } catch (e) {
      console.warn("[fmo-map] JSON parse failed:", id, e);
      return fallback;
    }
  }

  function layerKey(type) {
    var t = String(type || "0");
    if (t === "1" || t === "MiningSector" || t === "miningSector") return "sector";
    if (t === "2" || t === "Quarry" || t === "quarry") return "quarry";
    if (t === "3" || t === "Factory" || t === "factory") return "factory";
    return "other";
  }

  function markerColor(key) {
    if (key === "sector") return "#4156a5";
    if (key === "quarry") return "#f7931e";
    if (key === "factory") return "#00a651";
    return "#6b7280";
  }

  function popupHtml(m, isRtl) {
    var name = m.companyName || m.name || "";
    var layer = m.layerLabel || m.layerType || "";
    var parts = ["<strong>" + escapeHtml(name) + "</strong>"];
    if (layer) parts.push("<div>" + escapeHtml(layer) + "</div>");
    if (m.profileUrl) {
      parts.push(
        '<a href="' +
          escapeAttr(m.profileUrl) +
          '">' +
          (isRtl ? "عرض الملف" : "View profile") +
          "</a>"
      );
    }
    return parts.join("");
  }

  function escapeHtml(s) {
    return String(s)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;");
  }

  function escapeAttr(s) {
    return escapeHtml(s).replace(/'/g, "&#39;");
  }

  function buildTileLayers(mapEl) {
    var layers = {};
    layers.standard = window.L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
      attribution: "&copy; OpenStreetMap contributors",
      maxZoom: 19
    });

    var satUrl = mapEl.getAttribute("data-satellite-url");
    var satAttr = mapEl.getAttribute("data-satellite-attribution") || "";
    if (satUrl && satUrl.indexOf("{") >= 0) {
      layers.satellite = window.L.tileLayer(satUrl, { attribution: satAttr, maxZoom: 19 });
    }

    var topoUrl = mapEl.getAttribute("data-topo-url");
    var topoAttr = mapEl.getAttribute("data-topo-attribution") || "";
    if (topoUrl && topoUrl.indexOf("{") >= 0) {
      layers.topo = window.L.tileLayer(topoUrl, { attribution: topoAttr, maxZoom: 19 });
    }

    return layers;
  }

  function loadMarkers(mapEl) {
    var dataId = mapEl.getAttribute("data-markers-id") || "facilities-map-markers-data";
    var inline = readJson(dataId, []);
    if (inline && inline.length) return Promise.resolve(inline);
    var url = mapEl.getAttribute("data-markers-url");
    if (!url) return Promise.resolve([]);
    return fetch(url, { credentials: "same-origin", headers: { Accept: "application/json" } })
      .then(function (r) {
        if (!r.ok) throw new Error("markers " + r.status);
        return r.json();
      })
      .catch(function (e) {
        console.warn("[fmo-map] markers fetch failed", e);
        return [];
      });
  }

  function initMap(mapEl, markers) {
    if (typeof window.L === "undefined") {
      console.warn("[fmo-map] Leaflet not loaded");
      return null;
    }

    markers = markers || [];
    var isRtl = document.documentElement.getAttribute("dir") === "rtl";
    var emptyEl = mapEl.parentElement && mapEl.parentElement.querySelector("[data-fmo-map-empty]");

    var map = window.L.map(mapEl, {
      scrollWheelZoom: false,
      maxBounds: FUJAIRAH_BOUNDS,
      maxBoundsViscosity: 0.6
    }).setView(FUJAIRAH_CENTER, 10);

    var tiles = buildTileLayers(mapEl);
    tiles.standard.addTo(map);

    var layerGroups = {
      sector: window.L.layerGroup(),
      quarry: window.L.layerGroup(),
      factory: window.L.layerGroup(),
      other: window.L.layerGroup()
    };
    Object.keys(layerGroups).forEach(function (k) {
      layerGroups[k].addTo(map);
    });

    var valid = [];
    (markers || []).forEach(function (company) {
      var lat = Number(company.latitude);
      var lng = Number(company.longitude);
      if (!lat || !lng || !isFinite(lat) || !isFinite(lng)) return;
      if (lat < 24.8 || lat > 25.8 || lng < 55.9 || lng > 56.7) return;

      var key = layerKey(company.layerType);
      var color = markerColor(key);
      var icon = window.L.divIcon({
        className: "fmo-map-marker",
        html:
          '<div class="fmo-map-pin" style="background:' +
          color +
          ';border:3px solid #fff;width:36px;height:36px;border-radius:50%;overflow:hidden;">' +
          (company.imageSrc
            ? '<img src="' + escapeAttr(company.imageSrc) + '" alt="" loading="lazy" width="36" height="36" style="width:100%;height:100%;object-fit:cover;" />'
            : "") +
          "</div>",
        iconSize: [36, 36],
        iconAnchor: [18, 18]
      });

      var marker = window.L.marker([lat, lng], { icon: icon });
      marker.bindPopup(popupHtml(company, isRtl));
      layerGroups[key].addLayer(marker);
      valid.push([lat, lng]);
    });

    if (!valid.length) {
      if (emptyEl) emptyEl.hidden = false;
      map.fitBounds(FUJAIRAH_BOUNDS, { padding: [24, 24] });
    } else if (valid.length === 1) {
      map.setView(valid[0], 12);
      if (emptyEl) emptyEl.hidden = true;
    } else {
      map.fitBounds(valid, { padding: [40, 40], maxZoom: 13 });
      if (emptyEl) emptyEl.hidden = true;
    }

    var overlays = {};
    overlays[isRtl ? "القطاعات التعدينية" : "Mining sectors"] = layerGroups.sector;
    overlays[isRtl ? "المحاجر" : "Quarries"] = layerGroups.quarry;
    overlays[isRtl ? "المصانع" : "Factories"] = layerGroups.factory;
    overlays[isRtl ? "أخرى / غير مصنّف" : "Other / unclassified"] = layerGroups.other;

    var bases = {};
    bases[isRtl ? "خريطة قياسية" : "Standard map"] = tiles.standard;
    if (tiles.satellite) bases[isRtl ? "قمر صناعي" : "Satellite"] = tiles.satellite;
    if (tiles.topo) bases[isRtl ? "طبوغرافية" : "Topographic"] = tiles.topo;

    window.L.control.layers(bases, overlays, { collapsed: false }).addTo(map);

    var filterRoot = mapEl.parentElement && mapEl.parentElement.querySelector("[data-fmo-map-filters]");
    if (filterRoot) {
      filterRoot.querySelectorAll("[data-fmo-layer]").forEach(function (input) {
        input.addEventListener("change", function () {
          var layer = layerGroups[input.getAttribute("data-fmo-layer")];
          if (!layer) return;
          if (input.checked) map.addLayer(layer);
          else map.removeLayer(layer);
        });
      });
    }

    setTimeout(function () {
      map.invalidateSize();
    }, 200);
    window.addEventListener(
      "resize",
      function () {
        map.invalidateSize();
      },
      { passive: true }
    );

    return map;
  }

  function lazyInit(mapEl) {
    if (mapEl.getAttribute("data-fmo-map-ready") === "1") return;
    var run = function () {
      if (mapEl.getAttribute("data-fmo-map-ready") === "1") return;
      mapEl.setAttribute("data-fmo-map-ready", "1");
      loadMarkers(mapEl)
        .then(function (markers) {
          try {
            initMap(mapEl, markers);
          } catch (e) {
            console.warn("[fmo-map] init failed", e);
            mapEl.innerHTML =
              '<p class="text-muted text-center p-4">' +
              (document.documentElement.getAttribute("dir") === "rtl"
                ? "تعذر تحميل الخريطة"
                : "Unable to load map") +
              "</p>";
          }
        });
    };

    if (mapEl.getAttribute("data-lazy") === "true" && "IntersectionObserver" in window) {
      var io = new IntersectionObserver(
        function (entries) {
          entries.forEach(function (entry) {
            if (entry.isIntersecting) {
              io.disconnect();
              run();
            }
          });
        },
        { rootMargin: "120px" }
      );
      io.observe(mapEl);
    } else {
      run();
    }
  }

  function boot() {
    document.querySelectorAll("[data-fmo-mining-map]").forEach(function (el) {
      try {
        lazyInit(el);
      } catch (e) {
        console.warn("[fmo-map] boot item failed", e);
      }
    });
  }

  window.FmoMiningSectorMap = { boot: boot, initMap: initMap };

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
