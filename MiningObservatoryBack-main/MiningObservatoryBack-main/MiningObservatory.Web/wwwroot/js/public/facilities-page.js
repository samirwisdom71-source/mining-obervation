(function () {
  "use strict";

  var FmoCharts = (function () {
    function titleBlock(cfg, isRtl) {
      var c = cfg || {};
      var text = (isRtl ? c.title : c.titleEn) || c.title || "";
      return {
        show: c.show !== false && !!text,
        text: text,
        left: c.left != null ? String(c.left) : "center",
        top: c.top != null ? String(c.top) : 8,
        padding: [0, 8, 12, 8],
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
      var block = {
        left: c.left != null ? String(c.left) : "center",
        orient: c.orient || "horizontal",
        show: c.show !== false,
      };
      if (c.top != null) {
        block.top = String(c.top);
      } else if (c.bottom != null) {
        block.bottom = String(c.bottom);
      } else {
        block.bottom = 0;
      }
      return block;
    }

    function normalizeData(chartData) {
      return (chartData || []).map(function (d) {
        return {
          name: String(d.name != null ? d.name : ""),
          value: Number(d.value) || 0,
        };
      });
    }

    function buildPieOption(data, titleConfig, legendConfig, isRtl, withRadius, options) {
      var title = titleBlock(titleConfig, isRtl);
      var externalTitle = !!(options && options.externalTitle);
      // Keep pie + colored labels below HTML title (or ECharts title) so they don't overlap.
      var centerY = title.show || externalTitle ? "62%" : "52%";
      var series = {
        type: "pie",
        radius: externalTitle ? ["18%", "42%"] : ["20%", "48%"],
        center: ["50%", centerY],
        data: data,
        label: {
          show: true,
          position: "outside",
          formatter: "{b}: {c}",
          fontSize: 13,
          fontWeight: "bold",
          fontFamily: "Cairo, sans-serif",
        },
        labelLine: { show: true, length: 12, length2: 10 },
      };
      if (withRadius) {
        series.itemStyle = { borderRadius: 10, borderColor: "#fff", borderWidth: 2 };
      }
      return {
        title: title,
        tooltip: { trigger: "item" },
        legend: legendBlock(legendConfig),
        series: [series],
      };
    }

    function buildOption(chartType, chartData, titleConfig, legendConfig, isRtl, options) {
      var data = normalizeData(chartData);
      var type = (chartType || "pie").toLowerCase();
      var externalTitle = !!(options && options.externalTitle);

      if (type.indexOf("bar") >= 0) {
        return {
          title: titleBlock(titleConfig, isRtl),
          tooltip: { trigger: "axis", axisPointer: { type: "shadow" } },
          grid: {
            left: "3%",
            right: "4%",
            bottom: "8%",
            top: externalTitle || (titleConfig && titleConfig.show !== false) ? "22%" : "18%",
            containLabel: true,
          },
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
        return buildPieOption(data, titleConfig, legendConfig, isRtl, withRadius, options);
      }

      return buildPieOption(data, titleConfig, legendConfig, isRtl, false, options);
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
        var externalTitle = !!el.closest(".fmo-metrics-chart-panel");
        var options = FmoCharts.buildOption(chartType, chartData, titleConfig, legendConfig, isRtl, {
          externalTitle: externalTitle,
        });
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

  function boot() {
    var attempts = 0;
    function tryInit() {
      if (typeof window.echarts !== "undefined") {
        initCharts();
        return;
      }
      attempts += 1;
      if (attempts < 40) {
        setTimeout(tryInit, 50);
      } else {
        console.warn("[facilities] ECharts not loaded after wait");
      }
    }
    tryInit();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
