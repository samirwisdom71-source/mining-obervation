const charts = new Map();

export function initChart(elementId, options) {
  const el = document.getElementById(elementId);
  if (!el || typeof window.echarts === 'undefined') {
    console.info('[portal] ECharts not loaded — add echarts.min.js for chart modules.');
    el && (el.innerHTML = '<div class="portal-chart-placeholder">ECharts scaffold</div>');
    return;
  }
  dispose(elementId);
  const chart = window.echarts.init(el);
  chart.setOption(options || { title: { text: 'Chart scaffold' } });
  charts.set(elementId, chart);
}

export function resize(elementId) {
  charts.get(elementId)?.resize();
}

export function dispose(elementId) {
  const c = charts.get(elementId);
  if (c) {
    c.dispose();
    charts.delete(elementId);
  }
}
