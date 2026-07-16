import { Inject, Injectable, OnDestroy } from '@angular/core';
import { DataAccessService } from './data-access.service';
import { Department } from '../models/department.model';
import {
  BehaviorSubject,
  Observable,
  ReplaySubject,
  Subject,
  combineLatest,
  forkJoin,
  map,
  of,
  shareReplay,
  switchMap,
  take,
  takeUntil,
  tap,
  filter,
} from 'rxjs';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';
import { Item } from '../models/item.model';
import { ItemEvent } from '../models/item-event.model';
import { HttpRequestState } from '../shared/http/http-request-state';

@Injectable({
  providedIn: 'root',
})
export class InventoryService implements OnDestroy {
  private readonly _onDestroy$: Subject<boolean> = new Subject<boolean>();

  // Departments State
  private _allDepartments$: BehaviorSubject<HttpRequestState<Department[]>> = new BehaviorSubject<
    HttpRequestState<Department[]>
  >({ isLoading: true });
  public allDepartments$: Observable<HttpRequestState<Department[]>> =
    this._allDepartments$.asObservable();

  private _isLoadingDepartments$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  public isLoadingDepartments$: Observable<boolean> = this._isLoadingDepartments$.asObservable();

  // All-departments items cache - warmed at app boot so the Inventory route
  // renders instantly instead of re-running the departments -> items waterfall.
  private _allDepartmentItems$: BehaviorSubject<HttpRequestState<Item[]>> = new BehaviorSubject<
    HttpRequestState<Item[]>
  >({ isLoading: true });
  public allDepartmentItems$: Observable<HttpRequestState<Item[]>> =
    this._allDepartmentItems$.asObservable();

  //public _selectedDepartment$: Subject<Department> = new Subject<Department>();
  public _selectedDepartment$: BehaviorSubject<Department | undefined> = new BehaviorSubject<
    Department | undefined
  >(undefined);
  public selectedDepartment$: Observable<Department | undefined> =
    this._selectedDepartment$.asObservable();
  // .pipe(shareReplay({ bufferSize: 1, refCount: true }));
  // .pipe(shareReplay(1));

  //how do you pick just one department? must get it in the frontend from a drop down menu
  public selectDepartment(department?: Department) {
    //next
    this._selectedDepartment$.next(department!);
  }

  // get all items from a certain department??
  public _selectedDepartmentItems$: Observable<HttpRequestState<Item[]>> =
    this.selectedDepartment$.pipe(
      switchMap((department: Department | undefined) => {
        console.log(department);
        return this.getDepartmentItems(department!);
      }),
      shareReplay(1)
    );

  private _selectedItemLotNumber$: ReplaySubject<string> = new ReplaySubject<string>();

  //get the selectedDepartmentitem from each department....
  public selectedDepartmentItem$: Observable<HttpRequestState<Item>> = combineLatest([
    this._selectedDepartmentItems$,
    this._selectedItemLotNumber$,
  ]).pipe(
    map(([itemState, itemId]) => {
      let output: HttpRequestState<Item> = {
        isLoading: itemState.isLoading,
        error: itemState.error,
      };

      if (itemState.isLoading || itemState.error) {
        return output;
      }
      output = {
        isLoading: false,
        value: itemState.value?.find((i) => i.id === itemId)!,
      };
      return output;
    }),

    shareReplay(1)
  );

  // DepartmentItemEvents State - history for a certain item
  public selectedDepartmentItemEvents$: Observable<HttpRequestState<ItemEvent[]>> =
    this.selectedDepartmentItem$.pipe(
      switchMap((itemState: HttpRequestState<Item>) => {
        if (itemState.isLoading || itemState.error) {
          throw new Error('Item is still loading or errored');
        }
        return this.getItemEvents(itemState?.value!);
      }),
      shareReplay(1)
    );

  // ItemQuantityProjection
  public itemQuantities$: Observable<HttpRequestState<ItemQuantityProjection[]>> =
    this.selectedDepartment$.pipe(
      switchMap((department?: Department) => this._dataAccess.getItemQuantities(department!))
    );

  // Per-department item quantity cache - keeps dashboard charts/KPIs from
  // re-fetching the same department's quantities on every render.
  private readonly _itemQuantitiesByDepartment = new Map<
    string,
    Observable<HttpRequestState<ItemQuantityProjection[]>>
  >();

  constructor(@Inject(DataAccessService) private readonly _dataAccess: DataAccessService) {}

  ngOnDestroy(): void {
    this._onDestroy$.next(true);
    this._onDestroy$.complete();
  }

  // Update State
  public showDepartmentLoadingIndicator(): void {
    this._isLoadingDepartments$.next(true);
  }

  public hideDepartmentLoadingIndicator(): void {
    this._isLoadingDepartments$.next(false);
  }

  public setSelectedItemLotNumber(lotNumber: string): void {
    this._selectedItemLotNumber$.next(lotNumber);
  }

  // Data Access
  public initialize(): void {
    this.showDepartmentLoadingIndicator();

    //if no department is loaded yet, then load it
    if (!this._allDepartments$.value.value) {
      this._dataAccess
        .getDepartments()
        .pipe(takeUntil(this._onDestroy$))
        .subscribe((state: HttpRequestState<Department[]>) => this._allDepartments$.next(state));

      this.loadAllDepartmentItems();
    }
  }

  // Fetches every department's items in parallel and caches the merged,
  // sorted result. Call refreshAllDepartmentItems() after a mutation to
  // invalidate the cache instead of forcing a full page reload.
  private loadAllDepartmentItems(): void {
    this.allDepartments$
      .pipe(
        filter((state) => !state.isLoading),
        take(1),
        switchMap((state) => {
          const departments = state.value ?? [];
          if (!departments.length) {
            return of<HttpRequestState<Item[]>>({ isLoading: false, value: [] });
          }

          return forkJoin(departments.map((d) => this._dataAccess.getDepartmentItems(d))).pipe(
            map((itemStates) => {
              const items = itemStates.flatMap((itemState) => itemState.value ?? []);
              items.sort((a, b) => a.technicalName.localeCompare(b.technicalName));
              return { isLoading: false, value: items };
            })
          );
        }),
        takeUntil(this._onDestroy$)
      )
      .subscribe((state) => this._allDepartmentItems$.next(state));
  }

  public refreshAllDepartmentItems(): void {
    this.loadAllDepartmentItems();
  }

  private getDepartmentItems(department: Department): Observable<HttpRequestState<Item[]>> {
    return this._dataAccess.getDepartmentItems(department);
  }

  public getItemQuantitiesForDepartment(
    department: Department
  ): Observable<HttpRequestState<ItemQuantityProjection[]>> {
    let cached$ = this._itemQuantitiesByDepartment.get(department.id);
    if (!cached$) {
      cached$ = this._dataAccess.getItemQuantities(department).pipe(shareReplay(1));
      this._itemQuantitiesByDepartment.set(department.id, cached$);
    }
    return cached$;
  }

  public refreshItemQuantities(department?: Department): void {
    if (department) {
      this._itemQuantitiesByDepartment.delete(department.id);
    } else {
      this._itemQuantitiesByDepartment.clear();
    }
  }

  public getItemEvents(item: Item): Observable<HttpRequestState<ItemEvent[]>> {
    return this._dataAccess.getItemEvents(item);
  }
}
