import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NO_ERRORS_SCHEMA } from '@angular/core';
import { of, throwError } from 'rxjs';

import { Home } from './home';
import { DataAccessService } from '../services/data-access.service';
import { InventoryService } from '../services/inventory.service';
import { Department } from '../models/department.model';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';

const makeDepartment = (id: string, name: string): Department =>
  new Department(id, name, name, [
    { rel: 'itemquantities', href: `https://api.test/${name}/quantities`, method: 'GET' },
  ]);

const makeQuantityProjection = (itemId: string): ItemQuantityProjection => {
  const proj = new ItemQuantityProjection();
  proj.itemId = itemId;
  proj.displayName = `Item ${itemId}`;
  proj.currentQuantity = 10;
  return proj;
};

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;
  let dataAccessSpy: jasmine.SpyObj<DataAccessService>;
  let inventoryServiceSpy: jasmine.SpyObj<InventoryService>;

  const mockDepartments: Department[] = [
    makeDepartment('dept-0', 'Chemistry'),
    makeDepartment('dept-1', 'Hematology'),
  ];

  const mockQuantities: ItemQuantityProjection[] = [
    makeQuantityProjection('item-1'),
    makeQuantityProjection('item-2'),
  ];

  beforeEach(async () => {
    dataAccessSpy = jasmine.createSpyObj('DataAccessService', ['getItemNotifications']);
    inventoryServiceSpy = jasmine.createSpyObj('InventoryService', [
      'initialize',
      'getItemQuantitiesForDepartment',
    ]);

    // allDepartments$ is a plain observable property on the real service, not
    // a method, so it's assigned directly rather than spied.
    (inventoryServiceSpy as any).allDepartments$ = of({ isLoading: false, value: mockDepartments });
    inventoryServiceSpy.getItemQuantitiesForDepartment.and.returnValue(
      of({ isLoading: false, value: mockQuantities })
    );
    dataAccessSpy.getItemNotifications.and.returnValue(of({ isLoading: false, value: [] }));

    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        provideHttpClientTesting(),
        provideHttpClient(),
        provideRouter([]),
        { provide: DataAccessService, useValue: dataAccessSpy },
        { provide: InventoryService, useValue: inventoryServiceSpy },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();
  });

  // Home reads InventoryService.allDepartments$ in a field initializer
  // (departments$), which runs at construction time — so any override of
  // allDepartments$ must happen before this is called, not after.
  function createComponent(): void {
    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;
  }

  it('should create', () => {
    createComponent();
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  describe('ngOnInit', () => {
    it('should populate ItemQuantity$ from department index 1', (done) => {
      createComponent();
      fixture.detectChanges();

      component.ItemQuantity$!.subscribe((quantities) => {
        expect(inventoryServiceSpy.getItemQuantitiesForDepartment).toHaveBeenCalledWith(
          mockDepartments[1]
        );
        expect(quantities).toEqual(mockQuantities);
        done();
      });
    });

    it('should populate DepartmentInformation$ from department index 0', (done) => {
      createComponent();
      fixture.detectChanges();

      component.DepartmentInformation$!.subscribe((quantities) => {
        expect(inventoryServiceSpy.getItemQuantitiesForDepartment).toHaveBeenCalledWith(
          mockDepartments[0]
        );
        expect(quantities).toEqual(mockQuantities);
        done();
      });
    });

    it('should set departmentCount$, notificationCount$ and dashboardStats$ after init', () => {
      createComponent();
      fixture.detectChanges();

      expect(component.departmentCount$).toBeDefined();
      expect(component.notificationCount$).toBeDefined();
      expect(component.dashboardStats$).toBeDefined();
    });
  });

  describe('department-derived observables', () => {
    it('should emit empty quantities when departments list is empty', (done) => {
      (inventoryServiceSpy as any).allDepartments$ = of({ isLoading: false, value: [] });
      createComponent();
      fixture.detectChanges();

      component.ItemQuantity$!.subscribe((quantities) => {
        expect(quantities).toEqual([]);
        done();
      });
    });

    it('should emit empty quantities when getItemQuantitiesForDepartment errors', (done) => {
      inventoryServiceSpy.getItemQuantitiesForDepartment.and.returnValue(
        throwError(() => new Error('Network error'))
      );
      createComponent();
      fixture.detectChanges();

      component.ItemQuantity$!.subscribe((quantities) => {
        expect(quantities).toEqual([]);
        done();
      });
    });

    it('should emit empty quantities when getItemQuantitiesForDepartment returns a null value', (done) => {
      inventoryServiceSpy.getItemQuantitiesForDepartment.and.returnValue(
        of({ isLoading: false, value: null as any })
      );
      createComponent();
      fixture.detectChanges();

      component.ItemQuantity$!.subscribe((quantities) => {
        expect(quantities).toEqual([]);
        done();
      });
    });

    it('should report departmentCount$ as 0 when departments list is empty', (done) => {
      (inventoryServiceSpy as any).allDepartments$ = of({ isLoading: false, value: [] });
      createComponent();
      fixture.detectChanges();

      component.departmentCount$!.subscribe((count) => {
        expect(count).toBe(0);
        done();
      });
    });
  });

  describe('dashboardStats$', () => {
    it('should compute totalCount from the combined chem/heme item quantities', (done) => {
      createComponent();
      fixture.detectChanges();

      component.dashboardStats$!.subscribe((stats) => {
        expect(stats.totalCount).toBe(mockQuantities.length * 2);
        done();
      });
    });
  });

  describe('itemquant$ BehaviorSubject', () => {
    it('should initialize with null', () => {
      createComponent();
      expect(component.itemquant$.getValue()).toBeNull();
    });

    it('should emit updated value when next is called', (done) => {
      createComponent();
      const projection = makeQuantityProjection('item-99');

      component.itemquantObserve.subscribe((val) => {
        if (val !== null) {
          expect(val).toEqual(projection);
          done();
        }
      });

      component.itemquant$.next(projection);
    });
  });
});
