/* Builds ECharts options like Angular render-chart (GrapRawData = series data, not full option). */
window.FmoCharts = (function () {
  "use strict";

  function normalizeAlign(val) {
    if (typeof val === "string") return val.trim().toLowerCase();
    if (val == null) return "center";
    return String(val);
  }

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

  function buildOption(chartType, chartData, titleConfig, legendConfig, isRtl) {
    var data = normalizeData(chartData);
    var type = (chartType || "pie").toLowerCase();

    if (type === "bar") {
      return {
        title: titleBlock(titleConfig, isRtl),
        tooltip: { trigger: "axis", axisPointer: { type: "shadow" } },
        xAxis: { type: "category", data: data.map(function (d) { return d.name; }) },
        yAxis: { type: "value" },
        series: [
          {
            type: "bar",
            data: data.map(function (d) { return d.value; }),
            itemStyle: { color: "#5470c6", borderRadius: [15, 15, 0, 0] },
            label: {
              show: true,
              position: "top",
              formatter: "{c}",
              fontSize: 14,
              fontWeight: "bold",
              fontFamily: "Cairo, sans-serif",
            },
          },
        ],
      };
    }

    if (type === "pie-borderradius" || type === "pie-borderradius") {
      return {
        title: titleBlock(titleConfig, isRtl),
        tooltip: { trigger: "item" },
        legend: legendBlock(legendConfig),
        series: [
          {
            type: "pie",
            radius: ["20%", "50%"],
            data: data,
            itemStyle: { borderRadius: 10, borderColor: "#fff", borderWidth: 2 },
            label: {
              show: true,
              position: "outside",
              formatter: "{b}: {c}",
              fontSize: 14,
              fontWeight: "bold",
              fontFamily: "Cairo, sans-serif",
            },
            labelLine: { show: true },
          },
        ],
      };
    }

    return {
      title: titleBlock(titleConfig, isRtl),
      tooltip: { trigger: "item" },
      legend: legendBlock(legendConfig),
      series: [
        {
          type: "pie",
          radius: ["20%", "50%"],
          data: data,
          label: {
            show: true,
            position: "outside",
            formatter: "{b}: {c}",
            fontSize: 14,
            fontWeight: "bold",
            fontFamily: "Cairo, sans-serif",
          },
        },
      ],
    };
  }

  return { buildOption: buildOption };
})();
