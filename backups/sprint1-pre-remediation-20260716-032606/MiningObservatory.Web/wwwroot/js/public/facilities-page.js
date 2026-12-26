(function () {
  "use strict";

  var FmoCharts = (function () {
    function titleBlock(cfg, isRtl) {
      var c = cfg || {};
      return {
        text: (isRtl ? c.title : c.titleEn) || c.title || "",
        left: c.left != null ? String(c.left) : "center",
        top: c.top != null ? String(c.top) : undefined,
        textStyle: {
          fontSize: c.fontSize || 16,
          fontWeight: "bold",
          fontFamily: "Cairo, sans-serif",
          color: c.color || "#333",
        },
      };
    }

    function legendBlock(cfg) {
      var c = cfg || {};
      return {
        left: c.left != null ? String(c.left) : "center",
        top: c.top != null ? String(c.top) : undefined,
        orient: c.orient || "horizontal",
        show: c.show !== false,
      };
    }

    function normalizeData(chartData) {
      return (chartData || []).map(function (d) {
        return {
          name: String(d.name != null ? d.name : ""),
          value: Number(d.value) || 0,
        };
      });
    }

    function buildPieOption(data, titleConfig, legendConfig, isRtl, withRadius) {
      var series = {
        type: "pie",
        radius: ["22%", "52%"],
        center: ["50%", "55%"],
        data: data,
        label: {
          show: true,
          position: "outside",
          formatter: "{b}: {c}",
          fontSize: 13,
          fontWeight: "bold",
          fontFamily: "Cairo, sans-serif",
        },
        labelLine: { show: true },
      };
      if (withRadius) {
        series.itemStyle = { borderRadius: 10, borderColor: "#fff", borderWidth: 2 };
      }
      return {
        title: titleBlock(titleConfig, isRtl),
        tooltip: { trigger: "item" },
        legend: legendBlock(legendConfig),
        series: [series],
      };
    }

    function buildOption(chartType, chartData, titleConfig, legendConfig, isRtl) {
      var data = normalizeData(chartData);
      var type = (chartType || "pie").toLowerCase();

      if (type.indexOf("bar") >= 0) {
        return {
          title: titleBlock(titleConfig, isRtl),
          tooltip: { trigger: "axis", axisPointer: { type: "shadow" } },
          grid: { left: "3%", right: "4%", bottom: "8%", top: "18%", containLabel: true },
          xAxis: { type: "category", data: data.map(function (d) { return d.name; }) },
          yAxis: { type: "value" },
          series: [
            {
              type: "bar",
              data: data.map(function (d) { return d.value; }),
              itemStyle: { color: "#5470c6", borderRadius: [12, 12, 0, 0] },
              label: { show: true, position: "top", formatter: "{c}", fontFamily: "Cairo, sans-serif" },
            },
          ],
        };
      }

      var withRadius = type.indexOf("pie") >= 0 && type.indexOf("border") >= 0;
      if (type.indexOf("pie") >= 0) {
        return buildPieOption(data, titleConfig, legendConfig, isRtl, withRadius);
      }

      return buildPieOption(data, titleConfig, legendConfig, isRtl, false);
    }

    return { buildOption: buildOption };
  })();

  function readJson(id, fallback) {
    var el = document.getElementById(id);
    if (!el) return fallback;
    try {
      return JSON.parse(el.textContent.trim());
    } catch (e) {
      console.warn("[facilities] JSON parse failed:", id, e);
      return fallback;
    }
  }

  function initCharts() {
    if (typeof window.echarts === "undefined") {
      console.warn("[facilities] ECharts not loaded");
      return;
    }

    var isRtl = document.documentElement.getAttribute("dir") === "rtl";

    document.querySelectorAll(".fmo-section-chart[data-chart-id]").forEach(function (el) {
      var id = el.getAttribute("data-chart-id");
      var chartType = el.getAttribute("data-chart-type") || "pie";
      var chartData = readJson("chart-data-" + id, []);
      var titleConfig = readJson("chart-title-" + id, {});
      var legendConfig = readJson("chart-legend-" + id, {});

      if (!chartData.length) {
        el.innerHTML = '<p class="text-muted text-center p-4">لا توجد بيانات للرسم</p>';
        return;
      }

      try {
        var options = FmoCharts.buildOption(chartType, chartData, titleConfig, legendConfig, isRtl);
        var chart = window.echarts.init(el, null, { renderer: "canvas" });
        chart.setOption(options, true);
        window.addEventListener(
          "resize",
          function () {
            chart.resize();
          },
          { passive: true }
        );
      } catch (e) {
        console.warn("[facilities] chart init failed", id, e);
        el.innerHTML = '<p class="text-danger text-center p-4">تعذر عرض الرسم البياني</p>';
      }
    });
  }

  function initMap() {
    if (typeof window.L === "undefined") return;

    var mapEl = document.getElementById("facilities-leaflet-map");
    var dataEl = document.getElementById("facilities-map-markers-data");
    if (!mapEl || !dataEl) return;

    var markers = readJson("facilities-map-markers-data", []);
    if (!markers.length) return;

    var map = window.L.map(mapEl).setView([25.276987, 56.34115], 9);
    window.L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
      attribution: "&copy; OpenStreetMap contributors",
    }).addTo(map);

    markers.forEach(function (company) {
      if (!company.latitude || !company.longitude) return;
      var icon = window.L.divIcon({
        className: "fmo-map-marker",
        html:
          '<div style="width:50px;height:50px;border-radius:50%;border:5px solid #fff;overflow:hidden;cursor:pointer;">' +
          '<img style="width:100%;height:100%;object-fit:cover;" src="' +
          (company.imageSrc || "") +
          '" alt=""></div>',
        iconSize: [50, 50],
        iconAnchor: [25, 25],
      });
      var marker = window.L.marker([company.latitude, company.longitude], { icon: icon }).addTo(map);
      if (company.profileUrl) {
        marker.on("click", function () {
          window.location.href = company.profileUrl;
        });
      }
    });

    setTimeout(function () {
      map.invalidateSize();
    }, 300);
  }

  function boot() {
    initCharts();
    initMap();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
