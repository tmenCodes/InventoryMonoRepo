import { Chart } from 'chart.js/auto';
import annotationPlugin from 'chartjs-plugin-annotation';

// Darkened from the stat-card tones (#f59e0b/#ef4444/#10b981) to clear the
// 3:1 WCAG non-text contrast minimum against the white chart-card surface —
// these also match graph-card.css's existing warning/critical badge colors.
export const CHART_COLORS = {
  warning: '#d97706',
  danger: '#dc2626',
  safe: '#059669',
  marker: '#1a202c',
};

let defaultsApplied = false;

export function applyChartDefaults(): void {
  if (defaultsApplied) {
    return;
  }
  defaultsApplied = true;

  Chart.register(annotationPlugin);

  Chart.defaults.font.family = "'Inter', sans-serif";
  Chart.defaults.font.size = 12;
  Chart.defaults.color = '#718096';

  Chart.defaults.plugins.legend.labels.usePointStyle = true;
  Chart.defaults.plugins.legend.labels.boxWidth = 8;
  Chart.defaults.plugins.legend.labels.padding = 16;

  Chart.defaults.plugins.tooltip.backgroundColor = '#1a202c';
  Chart.defaults.plugins.tooltip.padding = 10;
  Chart.defaults.plugins.tooltip.cornerRadius = 8;
  Chart.defaults.plugins.tooltip.titleFont = { family: "'Inter', sans-serif", weight: 'bold' };
  Chart.defaults.plugins.tooltip.bodyFont = { family: "'Inter', sans-serif" };

  Chart.defaults.scale.grid.color = '#edf2f7';
  Chart.defaults.scale.ticks.color = '#718096';
}

/**
 * Builds one annotation per category, each a vertical tick confined to that
 * category's row on a horizontal (indexAxis: 'y') bar chart — the classic
 * bullet-chart threshold marker, since each item has its own warning threshold.
 */
export function buildThresholdAnnotations(labels: string[], thresholds: number[]) {
  return labels.reduce<Record<string, any>>((annotations, label, index) => {
    annotations[`threshold-${index}`] = {
      type: 'line',
      yMin: label,
      yMax: label,
      xMin: thresholds[index],
      xMax: thresholds[index],
      borderColor: CHART_COLORS.marker,
      borderWidth: 3,
    };
    return annotations;
  }, {});
}

export function barColorByStatus(
  current: number[],
  warningThresholds: number[],
  criticalThresholds: number[]
): string[] {
  return current.map((value, index) => {
    if (value <= criticalThresholds[index]) return CHART_COLORS.danger;
    if (value <= warningThresholds[index]) return CHART_COLORS.warning;
    return CHART_COLORS.safe;
  });
}
