import { Component } from '@angular/core';
import { inject } from '@angular/core';
import { DataAccessService } from '../services/data-access.service';
import { Item } from '../models/item.model';
import { InventoryService } from '../services/inventory.service';
import { Department } from '../models/department.model';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';
import {
  Observable,
  of,
  tap,
  map,
  BehaviorSubject,
  catchError,
  filter,
  switchMap,
  concatMap,
  startWith,
  combineLatest,
  shareReplay,
} from 'rxjs';
import { Chart, registerables } from 'chart.js/auto';
import { HttpRequestState } from '../shared/http/http-request-state';

import { Homegraph } from '../Graph/homegraph/homegraph';

import { CommonModule } from '@angular/common';

import { signal } from '@angular/core';
import { HemeGraph } from '../Graph/heme-graph/heme-graph';
Chart.register(...registerables);

export interface DashboardStats {
  warningCount: number;
  totalCount: number;
  expiredCount: number;
  newCount: number;
}

@Component({
  selector: 'app-home',
  imports: [Homegraph, CommonModule, HemeGraph],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  constructor() {}
  today = new Date();
  readonly DataAccessService = inject(DataAccessService);
  readonly InventoryService = inject(InventoryService);
  departmentItemsArray: Item[] = [];
  itemquant$: BehaviorSubject<ItemQuantityProjection | null> =
    new BehaviorSubject<ItemQuantityProjection | null>(null);

  itemquantObserve: Observable<ItemQuantityProjection | null> = this.itemquant$.asObservable();

  ItemQuantity: ItemQuantityProjection[] = [];
  ItemQuantity$?: Observable<ItemQuantityProjection[]>;
  DepartmentInformation$?: Observable<ItemQuantityProjection[]>;
  dashboardStats$?: Observable<DashboardStats>;
  departmentCount$?: Observable<number>;
  notificationCount$?: Observable<number>;

  // Reads from InventoryService's cached, boot-warmed departments list instead
  // of each loader independently re-fetching /Departments.
  private readonly departments$: Observable<Department[]> = this.InventoryService.allDepartments$.pipe(
    filter((state) => !state.isLoading),
    map((state) => state.value ?? []),
    shareReplay(1)
  );

  ngOnInit() {
    //index is either 0 or 1 depending on which department to load
    this.ItemQuantity$ = this.loadDepartmentItemQuantities(1);
    this.DepartmentInformation$ = this.loadDepartmentItemQuantities(0);
    this.departmentCount$ = this.loadDepartmentCount();
    this.notificationCount$ = this.loadNotificationCount();
    this.loadDashboardStats();
  }

  private loadDepartmentItemQuantities(departmentIndex: number): Observable<ItemQuantityProjection[]> {
    return this.departments$.pipe(
      switchMap((departments) => {
        const department = departments[departmentIndex];
        if (!department) {
          return of([]);
        }
        return this.InventoryService.getItemQuantitiesForDepartment(department).pipe(
          map((res) => res.value ?? [])
        );
      }),
      catchError((err) => {
        console.error('Failed to load department item quantities', err);
        return of([]);
      })
    );
  }

  private loadDepartmentCount(): Observable<number> {
    return this.departments$.pipe(
      map((departments) => departments.length),
      catchError(() => of(0))
    );
  }

  private loadNotificationCount(): Observable<number> {
    return this.departments$.pipe(
      switchMap((departments) => {
        const targets = departments.slice(0, 2);
        if (!targets.length) {
          return of(0);
        }
        return combineLatest(
          targets.map((department) =>
            this.DataAccessService.getItemNotifications(department).pipe(
              map((state) => state.value?.length ?? 0),
              catchError(() => of(0))
            )
          )
        ).pipe(map((counts) => counts.reduce((sum, count) => sum + count, 0)));
      }),
      catchError(() => of(0))
    );
  }

  loadDashboardStats(): void {
    this.dashboardStats$ = combineLatest([this.ItemQuantity$!, this.DepartmentInformation$!]).pipe(
      map(([chemItems, hemeItems]) => {
        const allItems = [...chemItems, ...hemeItems];
        const now = new Date();
        return {
          warningCount: allItems.filter((i) => i.currentQuantity <= i.warningThreshold).length,
          totalCount: allItems.length,
          expiredCount: allItems.filter((i) => i.expiration && new Date(i.expiration) < now).length,
          newCount: allItems.filter((i) => i.isNew).length,
        };
      })
    );
  }
}
