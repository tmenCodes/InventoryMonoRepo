
import { Injectable, OnDestroy } from '@angular/core';
import { DataAccessService } from './data-access.service';
import { ItemNotificationProjection } from '../models/item-notification-projection.model';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';
import { BehaviorSubject, Observable, Subject, shareReplay, switchMap, takeUntil } from 'rxjs';
import { Department } from '../models/department.model';
import { HttpRequestState } from '../shared/http/http-request-state';
import { tap } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  private readonly _onDestroy$: Subject<boolean> = new Subject<boolean>();

  // Departments State
  private _allDepartments$: BehaviorSubject<HttpRequestState<Department[]>> = new BehaviorSubject<
    HttpRequestState<Department[]>
  >({ isLoading: true });

  public allDepartments$: Observable<HttpRequestState<Department[]>> =
    this._allDepartments$.asObservable();

  private _isLoadingDepartments$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  public isLoadingDepartments$: Observable<boolean> = this._isLoadingDepartments$.asObservable();

  //set the default department as 'chemistry' for now
  // private _selectedDepartment$: Subject<Department> = new Subject<Department>();
  public _selectedDepartment$: BehaviorSubject<Department> = new BehaviorSubject<Department>(
    Department.getLoadingDefault()
  );

  public selectedDepartment$: Observable<Department> = this._selectedDepartment$
    .asObservable()
    .pipe(shareReplay(1));
  // public defaultDeparment$: Observable<Department> =  this.selectedDepartment$.subscribe();

  public departmentItemNotifications$: Observable<HttpRequestState<ItemNotificationProjection[]>> =
    this.selectedDepartment$.pipe(
      tap((x: Department) => console.log('this is selected department' + x.displayName)),
      switchMap((department: Department) => this._dataAccess.getItemNotifications(department))
    );


  public departmentItemsNotifications$: Observable<HttpRequestState<ItemQuantityProjection[]>> =
    this.selectedDepartment$.pipe(
      tap((x: Department) =>
        console.log('this is form the department ItemNotifications ' + x.displayName)
      ),
      switchMap((department: Department) => this._dataAccess.getItemQuantities(department))
    );

  private showDepartmentLoadingIndicator(): void {
    this._isLoadingDepartments$.next(true);
  }

  constructor(private readonly _dataAccess: DataAccessService) {}

  ngOnDestroy(): void {
    this._onDestroy$.next(true);
    this._onDestroy$.complete();
  }

  public initialize(): void {
    this.showDepartmentLoadingIndicator();

    if (!this._allDepartments$.value.value) {
      this._dataAccess
        .getDepartments()
        //this limits when the component-this._datacess.getdepartments get destroyed
        // .pipe(takeUntil(this._onDestroy$))
        .subscribe((state: HttpRequestState<Department[]>) => {
          this._allDepartments$.next(state);
          console.log(this._allDepartments$.value);
        });
    }
  }

  public selectDepartment(department: Department): void {
    this._selectedDepartment$.next(department);
  }
}
