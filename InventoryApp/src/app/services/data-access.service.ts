import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, forkJoin, map, of, startWith, switchMap, filter } from 'rxjs';
import { Department } from '../models/department.model';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';
import { Link } from '../models/link.model';
import { Item } from '../models/item.model';
import { ItemEvent } from '../models/item-event.model';
import { ItemNotificationProjection } from '../models/item-notification-projection.model';
import { HttpRequestState } from '../shared/http/http-request-state';
import { DepartmentRelationships } from '../models/link-retriever.interface';
import { HttpHeaders } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface SearchResultItem {
  item: Item;
  department: Department;
}

const HTTP_URL_BASE = environment.apiBaseUrl;
interface IDepartmentResponse {
  departments: Department[];
}

interface IItemResponse {
  items: Item[];
}

interface IItemEventsResponse {
  events: ItemEvent[];
}

// TODO - fix API to return property 'quantities' instead.
interface IItemQuantityResponse {
  items: ItemQuantityProjection[];
}

// TODO - fix API to return property 'notifications' instead.
interface IItemNotificationResponse {
  itemNotificationProjections: ItemNotificationProjection[];
}

@Injectable({
  providedIn: 'root',
})
export class DataAccessService {
  constructor(private readonly _http: HttpClient) {}

  public getDepartments(): Observable<HttpRequestState<Department[]>> {
    const HTTP_URL_DEPARTMENTS: string = '/Departments';
    const endpointUrl = HTTP_URL_BASE + HTTP_URL_DEPARTMENTS;

    return this._http.get<IDepartmentResponse>(endpointUrl).pipe(
      map((resp) => resp.departments),
      map((departments) => {
        return departments.map((d: Department) => {
          return new Department(d.id, d.technicalName, d.displayName, d.links);
        });
      }),
      //the final map to convert to HttpRequestState
      map((depts: Department[]) => ({ isLoading: false, value: depts })),
      startWith({ isLoading: true }),
      catchError((error: Error) => of({ isLoading: false, error }))
    );
  }

  public getSingleDepartment(GuidId: string): Observable<HttpRequestState<Department>> {
    const HTTP_URL_DEPARTMENTS: string = '/Departments';
    const endpointUrl = HTTP_URL_BASE + HTTP_URL_DEPARTMENTS + '/' + GuidId;

    return this._http.get<Department>(endpointUrl).pipe(
      map((depts) => ({ isLoading: false, value: depts })),
      // startWith({ isLoading: true }),
      catchError((error: Error) => of({ isLoading: false, error }))
    );
  }

  public links: Link[] = [];
  getLinkFor(departmnent: Department, relationship: DepartmentRelationships): Link {
    return departmnent.links.find((link: Link) => link.rel === relationship)!;
  }

  public getDepartmentItems(department: Department): Observable<HttpRequestState<Item[]>> {
    const ITEMS_RELATIONSHIP = 'items';
    var endpointUrl: string = '';
    endpointUrl = this.getLinkFor(department, ITEMS_RELATIONSHIP).href;

    return this._http.get<IItemResponse>(endpointUrl).pipe(
      map((resp) => resp.items),

      map((items) => {
        return items.map((i) => {
          return new Item(
            i.technicalName,
            i.displayName,
            i.description,
            i.lotNumber,
            i.isCurrent,
            i.isNew,
            i.warning,
            i.critical,
            i.countPerShippingBox,
            i.id,
            i.links,
            i.expirationDate
          );
        });
      }),

      map((deptItems: Item[]) => ({ isLoading: false, value: deptItems })),
      startWith({ isLoading: true }),
      catchError((error: Error) => of({ isLoading: false, error }))
    );
  }

  public getItemEvents(item: Item): Observable<HttpRequestState<ItemEvent[]>> {
    const EVENTS_RELATIONSHIP = 'events';
    const endpointUrl: string = item.getLinkFor(EVENTS_RELATIONSHIP).href;
    return this._http.get<IItemEventsResponse>(endpointUrl).pipe(
      map((resp) => resp.events),
      map((itemEvents: ItemEvent[]) => ({ isLoading: false, value: itemEvents })),
      startWith({ isLoading: true }),
      catchError((error: Error) => of({ isLoading: false, error }))
    );
  }

  public getItemBarCode(item: Item): string {
    const barcodeLink = item.links.find((l) => l.rel === 'barcode');
    return barcodeLink?.href ?? '';
  }

  public getItemQuantities(
    department: Department
  ): Observable<HttpRequestState<ItemQuantityProjection[]>> {
    const HTTP_REL_ITEM_QUANTITIES = 'itemquantities';

    var endpointUrl = department.links.find(
      (link: Link) => link.rel == HTTP_REL_ITEM_QUANTITIES
    )?.href;
    console.log(endpointUrl);
    if (endpointUrl) {
      return this._http.get<IItemQuantityResponse>(endpointUrl).pipe(
        map((resp) => {
          let itemQuantities = resp.items;
          return { isLoading: false, value: itemQuantities };
        }),
        //  startWith({ isLoading: true }),
        catchError((error: Error) => of({ isLoading: false, error }))
      );
    }

    throw new Error('Invalid item quantity projection URL provided');
  }

  public getItemNotifications(
    department: Department
  ): Observable<HttpRequestState<ItemNotificationProjection[]>> {
    const HTTP_REL_ITEM_NOTIFICATIONS = 'itemnotifications';
    const endpointUrl = department.links.find(
      (link: Link) => link.rel == HTTP_REL_ITEM_NOTIFICATIONS
    )?.href;

    if (endpointUrl) {
      return this._http.get<IItemNotificationResponse>(endpointUrl).pipe(
        map((resp) => {
          const notifications: ItemNotificationProjection[] = resp.itemNotificationProjections;
          return { isLoading: false, value: notifications };
        }),
        startWith({ isLoading: true }),
        catchError((error: Error) => of({ isLoading: false, error }))
      );
    }

    throw new Error('Invalid item notification projection URL provided');
  }

  public createItem(departmentId: string, item: any): Observable<any> {
    //  const endpointUrl = HTTP_URL_BASE + '/Departments/' + departmentId + '/Items/Create';
    // const endpointUrl = `https://localhost:7241/api/Departments/${departmentId}/Items/Create`;

    const endpointUrl = HTTP_URL_BASE + `/Departments/${departmentId}/Items/Create`;

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
    });

    return this._http.post<Item>(endpointUrl, item, { headers: headers });
  }

  public createItemQuantityProjection(
    departmentId: string,
    itemquantityprojection: any
  ): Observable<any> {
    // const endpointUrl = `https://localhost:7241/api/Departments/${departmentId}/ItemQuantities`;
    const endpointUrl = HTTP_URL_BASE + `/Departments/${departmentId}/ItemQuantities`;
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
    });

    return this._http.post<Item>(endpointUrl, itemquantityprojection, { headers: headers });
  }

  public updateItemandItemProjections(departmentId: string, item: any): Observable<any> {
    //  const endpointUrl = `https://localhost:7241/api/Departments/${departmentId}/Items/Update`;
    const endpointUrl = HTTP_URL_BASE + `/Departments/${departmentId}/Items/Update`;
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
      }),
    };

    return this._http.put<Item>(endpointUrl, item, httpOptions);
  }

  public searchItems(
    query: string,
    type: string = 'all'
  ): Observable<HttpRequestState<SearchResultItem[]>> {
    const lowerQuery = query.trim().toLowerCase();
    if (!lowerQuery) return of({ isLoading: false, value: [] });

    const matchesQuery = (item: Item): boolean => {
      switch (type) {
        case 'name':
          return (
            item.displayName.toLowerCase().includes(lowerQuery) ||
            item.technicalName.toLowerCase().includes(lowerQuery)
          );
        case 'lot':
          return item.lotNumber.toLowerCase().includes(lowerQuery);
        case 'id':
          return item.id.toLowerCase().includes(lowerQuery);
        default:
          return (
            item.displayName.toLowerCase().includes(lowerQuery) ||
            item.technicalName.toLowerCase().includes(lowerQuery) ||
            item.lotNumber.toLowerCase().includes(lowerQuery) ||
            item.id.toLowerCase().includes(lowerQuery)
          );
      }
    };

    return this.getDepartments().pipe(
      switchMap((deptState) => {
        if (deptState.error || !deptState.value?.length) {
          return of({ isLoading: false, value: [] as SearchResultItem[], error: deptState.error });
        }

        const itemRequests = deptState.value.map((dept) =>
          this.getDepartmentItems(dept).pipe(
            map((itemState) => ({ dept, items: itemState.value ?? [] }))
          )
        );

        return forkJoin(itemRequests).pipe(
          map((results) => {
            const matched: SearchResultItem[] = results.flatMap(({ dept, items }) =>
              items.filter(matchesQuery).map((item) => ({ item, department: dept }))
            );
            return { isLoading: false, value: matched };
          })
        );
      }),
      startWith({ isLoading: true }),
      catchError((error: Error) => of({ isLoading: false, error }))
    );
  }
}
