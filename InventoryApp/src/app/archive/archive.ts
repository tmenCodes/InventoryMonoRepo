import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild,
  ElementRef,
  signal,
  afterEveryRender,
  inject,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { Subject, filter, map, takeUntil } from 'rxjs';
import { Chart, registerables } from 'chart.js/auto';
import { InventoryService } from '../services/inventory.service';
import { Department } from '../models/department.model';
import { Item } from '../models/item.model';
import { ItemId } from '../shared/item-id/item-id';

Chart.register(...registerables);

interface DepartmentGroup {
  deptName: string;
  count: number;
}

@Component({
  selector: 'app-archive',
  imports: [CommonModule, NgbDropdownModule, ItemId],
  templateUrl: './archive.html',
  styleUrl: './archive.css',
})
export class Archive implements OnInit, OnDestroy {
  private readonly inventoryService = inject(InventoryService);

  @ViewChild('expiredChart') chartRef?: ElementRef;

  private readonly destroy$ = new Subject<void>();

  isLoading = signal(true);
  hasError = signal(false);
  // Unfiltered — backs the KPI cards and chart so they stay constant
  // regardless of the table's department filter.
  allExpiredItems = signal<Item[]>([]);
  // Reflects the department filter — backs the table only.
  expiredItems = signal<Item[]>([]);
  dropDownMenuSignal = signal<Department[]>([]);

  displaydepartmentName: string = 'All Items';

  private chart: any;

  constructor() {
    afterEveryRender(() => this.buildChart());
  }

  ngOnInit(): void {
    this.loadDropdownDepartments();
    this.loadAllExpiredItems();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
    this.destroy$.next();
    this.destroy$.complete();
  }

  get totalExpired(): number {
    return this.allExpiredItems().length;
  }

  expiredCountFor(deptName: string): number {
    return this.allExpiredItems().filter(
      (item) => this.departmentNameFor(item).toLowerCase() === deptName.toLowerCase()
    ).length;
  }

  isExpired(expirationDate?: Date): boolean {
    return !!expirationDate && new Date(expirationDate) < new Date();
  }

  daysExpired(date: Date | string): number {
    const diff = new Date().getTime() - new Date(date).getTime();
    return Math.max(0, Math.floor(diff / (1000 * 60 * 60 * 24)));
  }

  // Items don't carry their department directly, but the HATEOAS self link
  // does: .../Departments/{deptId}/Items/{itemId} — same technique inventory.ts
  // uses in loadItemProjections().
  private departmentIdFor(item: Item): string {
    return item.links?.[0]?.href.split('/')[5] ?? '';
  }

  departmentNameFor(item: Item): string {
    const deptId = this.departmentIdFor(item);
    return this.dropDownMenuSignal().find((dept) => dept.id === deptId)?.displayName ?? 'Unknown';
  }

  private loadDropdownDepartments(): void {
    this.inventoryService.allDepartments$
      .pipe(
        map((state) => state.value ?? []),
        filter((departments) => departments.length > 0),
        takeUntil(this.destroy$)
      )
      .subscribe((departments) => this.dropDownMenuSignal.set(departments));
  }

  private loadAllExpiredItems(): void {
    this.inventoryService.allDepartmentItems$
      .pipe(
        filter((state) => !state.isLoading),
        map((state) => state.value ?? []),
        takeUntil(this.destroy$)
      )
      .subscribe({
        next: (items) => {
          const expired = items.filter((item) => this.isExpired(item.expirationDate));
          this.allExpiredItems.set(expired);
          this.expiredItems.set(expired);
          this.isLoading.set(false);
        },
        error: () => {
          this.hasError.set(true);
          this.isLoading.set(false);
        },
      });
  }

  choiceofDepartment(department: Department): void {
    this.displaydepartmentName = 'Items For ' + department.displayName;
    this.inventoryService.selectDepartment(department);
    this.inventoryService._selectedDepartmentItems$
      .pipe(
        map((state) => state.value ?? []),
        takeUntil(this.destroy$)
      )
      .subscribe((items) => {
        this.expiredItems.set(items.filter((item) => this.isExpired(item.expirationDate)));
      });
  }

  reload(): void {
    this.displaydepartmentName = 'All Items';
    this.expiredItems.set(this.allExpiredItems());
  }

  private departmentGroups(): DepartmentGroup[] {
    const counts = new Map<string, number>();
    for (const item of this.allExpiredItems()) {
      const deptName = this.departmentNameFor(item);
      counts.set(deptName, (counts.get(deptName) ?? 0) + 1);
    }
    return Array.from(counts, ([deptName, count]) => ({ deptName, count }));
  }

  private buildChart(): void {
    const groups = this.departmentGroups();
    if (!groups.length || !this.chartRef?.nativeElement) return;

    this.chart?.destroy();

    const ctx: CanvasRenderingContext2D = this.chartRef.nativeElement.getContext('2d');
    this.chart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: groups.map((g) => g.deptName),
        datasets: [
          {
            label: 'Expired Items',
            data: groups.map((g) => g.count),
            backgroundColor: groups.map(
              (_, i) => ['rgba(239,68,68,0.8)', 'rgba(245,158,11,0.8)', 'rgba(220,38,38,0.75)'][i % 3]
            ),
            borderColor: groups.map((_, i) => ['#ef4444', '#f59e0b', '#dc2626'][i % 3]),
            borderWidth: 1,
            borderRadius: 6,
          },
        ],
      },
      options: {
        responsive: true,
        aspectRatio: 2.5,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: (ctx) => ` ${ctx.parsed.y} expired item${ctx.parsed.y === 1 ? '' : 's'}`,
            },
          },
        },
        scales: {
          x: { grid: { display: false } },
          y: {
            beginAtZero: true,
            ticks: { stepSize: 1 },
            grid: { color: 'rgba(0,0,0,0.05)' },
          },
        },
      },
    });
  }
}
