import { Component } from '@angular/core';
import {
  afterNextRender,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  OnChanges,
} from '@angular/core';
import { Input, SimpleChanges } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Department } from '../../models/department.model';
import { ItemQuantityProjection } from '../../models/item-quantity-projection.model';
import { Chart, registerables } from 'chart.js/auto';
import { ViewChild, ElementRef } from '@angular/core';
import {
  CHART_COLORS,
  applyChartDefaults,
  barColorByStatus,
  buildThresholdAnnotations,
} from '../../shared/chart-theme';

Chart.register(...registerables);
applyChartDefaults();

@Component({
  selector: 'app-heme-graph',
  imports: [RouterLink],
  templateUrl: './heme-graph.html',
  styleUrl: './heme-graph.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HemeGraph {
  @Input({ required: true }) Departmento?: ItemQuantityProjection[] | null;

  chart: any;
  pieChart: any;
  chartLabels: string[] = [];
  currentAmount: number[] = [];
  warningAmount: number[] = [];
  criticalAmount: number[] = [];
  numberofWarningItems: number = 0;
  totalItems: number = 0;
  private viewInitialized = false;

  constructor() {
    //code here only runs in browser once, after the view has been initialized (post-SSR)
    afterNextRender(() => {
      this.viewInitialized = true;
      this.createBarChart();
      this.createPieChart();
    });
  }

  @ViewChild('BarChart', { static: true }) inputRef!: ElementRef;
  @ViewChild('PieChart', { static: true }) inputRef1!: ElementRef;
  warningItems: ItemQuantityProjection[] = [];
  ngOnChanges(changes: SimpleChanges): void {
    //use ngonchanges to detect for @input changes !!!!!
    if (changes['Departmento']) {
      this.currentAmount = this.Departmento!.map((value) => value.currentQuantity);
      this.warningAmount = this.Departmento!.map((value) => value.warningThreshold);
      this.criticalAmount = this.Departmento!.map((value) => value.criticalThreshold);
      this.chartLabels = this.Departmento!.map((value) => value.displayName);

      this.totalItems = this.Departmento!.length;

      const allWarningItems = this.Departmento!.filter(
        (itemQuant) => itemQuant.currentQuantity <= itemQuant.warningThreshold
      );
      this.numberofWarningItems = allWarningItems.length;

      //limit array size to only 2 for now
      this.warningItems = allWarningItems
        .sort((a, b) => this.severityRatio(a) - this.severityRatio(b))
        .slice(0, 2);

      if (this.viewInitialized) {
        this.createBarChart();
        this.createPieChart();
      }
    }
  }

  isCritical(item: ItemQuantityProjection): boolean {
    return item.currentQuantity <= item.criticalThreshold;
  }

  private severityRatio(item: ItemQuantityProjection): number {
    return item.currentQuantity / (item.warningThreshold || 1);
  }

  createPieChart() {
    if (this.pieChart) {
      this.pieChart.destroy();
    }
    const canvas: HTMLCanvasElement = this.inputRef1.nativeElement;
    const ctx = canvas.getContext('2d');

    this.pieChart = new Chart(ctx!, {
      type: 'pie', // Set the type to 'bar'
      data: {
        labels: ['Warning Items', 'Safe Items'],
        datasets: [
          {
            label: 'Item Status',
            data: [this.numberofWarningItems, this.totalItems - this.numberofWarningItems],
            backgroundColor: [CHART_COLORS.warning, CHART_COLORS.safe],
            borderWidth: 0,
          },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          tooltip: {
            callbacks: {
              label: (item) => {
                const total = this.totalItems || 1;
                const percent = Math.round((Number(item.raw) / total) * 100);
                return `${item.label}: ${item.formattedValue} (${percent}%)`;
              },
            },
          },
        },
      },
    });
  }

  ngOnDestroy() {
    if (this.chart) {
      this.chart.destroy();
    }
    if (this.pieChart) {
      this.pieChart.destroy();
    }
  }

  createBarChart() {
    if (this.chart) {
      this.chart.destroy();
    }

    const canvas: HTMLCanvasElement = this.inputRef.nativeElement;
    const ctx = canvas.getContext('2d');

    this.chart = new Chart(ctx!, {
      type: 'bar',
      data: {
        labels: this.chartLabels,
        datasets: [
          {
            label: 'Current Quantity',
            data: this.currentAmount,
            backgroundColor: barColorByStatus(this.currentAmount, this.warningAmount, this.criticalAmount),
            borderRadius: 4,
            maxBarThickness: 24,
          },
        ],
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: (item) =>
                `Current: ${item.formattedValue} units (threshold ${this.warningAmount[item.dataIndex]})`,
            },
          },
          annotation: {
            annotations: buildThresholdAnnotations(this.chartLabels, this.warningAmount),
          },
        },
        scales: {
          x: {
            beginAtZero: true,
            title: { display: true, text: 'Quantity' },
          },
          y: {
            ticks: { autoSkip: false },
          },
        },
      },
    });
  }
}
