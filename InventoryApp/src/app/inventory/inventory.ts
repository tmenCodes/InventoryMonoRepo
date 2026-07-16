import { ChangeDetectorRef, Component, Inject, signal } from '@angular/core';
import { NgbModal, NgbSlide } from '@ng-bootstrap/ng-bootstrap';
//import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { TemplateRef } from '@angular/core';
import { DataAccessService } from '../services/data-access.service';
import { InventoryService } from '../services/inventory.service';
import { HttpClient } from '@angular/common/http';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { environment } from '../../environments/environment';

import { tap, switchMap, filter, takeUntil, map } from 'rxjs';
import { DatePipe } from '@angular/common';
import { Department } from '../models/department.model';
import { CommonModule } from '@angular/common';
import { OnDestroy } from '@angular/core';
import { Subject, take, catchError } from 'rxjs';
import { Item } from '../models/item.model';
import { Form, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ItemId } from '../shared/item-id/item-id';
import { ToastService } from '../shared/toast/toast.service';

interface UpdateItemEvent {
  departmentId: string;
  itemId: string;
  itemTypeUpdate: ItemTypeUpdate;
}

interface ItemTypeUpdate {
  type: string;
  metadata: EventMetadata;
}

interface EventMetadata {
  ItemId: string;
  Quantity: number;
  // reason: string;
}

export enum EventType {
  ItemReceived = 1,
  ItemUsed = 2,
  ItemAdjusted = 3,
}

// ItemId (required) = the Guid id of the parent item
///     * Quantity (required) = amount of item that is changing in this event
///     * Reason (only for ItemAdjusted events) = integer value corresponding to the ItemAdjustedReasons option

@Component({
  selector: 'app-inventory',
  templateUrl: './inventory.html',
  imports: [CommonModule, ReactiveFormsModule, NgbDropdownModule, ItemId],
  providers: [DatePipe],
  styleUrl: './inventory.css',
})
export class Inventory implements OnDestroy {
  constructor(
    private readonly DataAccessService: DataAccessService,
    private readonly InventoryService: InventoryService,
    private datePipe: DatePipe,
    private http: HttpClient,
    private modalService: NgbModal,
    private toastService: ToastService
  ) {}

  private myModal: any;

  private destroy$ = new Subject<void>();
  unfilteredArray: any[] = [];
  departments: any[] = [];

  departmentItems = signal<Item[]>([]);
  // Unfiltered — backs the KPI cards so they stay constant regardless of
  // the table's department filter, matching the archive page's behavior.
  allDepartmentItems = signal<Item[]>([]);
  isLoading = signal(true);
  hasError = signal(false);
  dropDownMenuSignal = signal<Department[]>([]);
  dropDownMenuItems: Department[] = [];

  displaydepartmentName: string = 'All Items';
  showModal: boolean = false;

  ngOnInit() {
    this.loadDropdownDepartments();
    this.loadAllDepartmentItems();
  }

  confirming = signal(false);

  open(content: TemplateRef<any>, item: Item) {
    this.loadItemProjections(item);
    this.confirming.set(false);

    this.modalService.open(content, {
      centered: true,
      size: 'lg',
    });
  }

  // Reads from InventoryService's cached, boot-warmed observable instead of
  // re-running the departments -> items fetch on every route entry.
  loadDropdownDepartments() {
    this.InventoryService.allDepartments$
      .pipe(
        map((state) => state.value ?? []),
        filter((departments) => departments.length > 0),
        takeUntil(this.destroy$)
      )
      .subscribe((departments) => {
        this.dropDownMenuItems = departments;
        this.dropDownMenuSignal.set(departments);
      });
  }

  loadAllDepartmentItems() {
    this.InventoryService.allDepartmentItems$
      .pipe(takeUntil(this.destroy$))
      .subscribe((state) => {
        this.isLoading.set(state.isLoading);
        this.hasError.set(!!state.error);
        if (state.value) {
          this.allDepartmentItems.set(state.value);
          this.departmentItems.set(state.value);
        }
      });
  }

  get totalItemCount(): number {
    return this.allDepartmentItems().length;
  }

  itemCountFor(deptName: string): number {
    return this.allDepartmentItems().filter(
      (item) => this.departmentNameFor(item).toLowerCase() === deptName.toLowerCase()
    ).length;
  }

  // Items don't carry their department directly, but the HATEOAS self link
  // does: .../Departments/{deptId}/Items/{itemId} — same technique
  // loadItemProjections() below already uses.
  private departmentIdFor(item: Item): string {
    return item.links?.[0]?.href.split('/')[5] ?? '';
  }

  private departmentNameFor(item: Item): string {
    return (
      this.dropDownMenuSignal().find((dept) => dept.id === this.departmentIdFor(item))
        ?.displayName ?? 'Unknown'
    );
  }

  choiceofDepartment(department: Department) {
    this.displaydepartmentName = 'Items For ' + department.displayName;

    //emit new event
    this.InventoryService.selectDepartment(department);
    //listen to new event-before emitting new event- new subject
    this.selectDepartment();
  }

  selectDepartment() {
    this.InventoryService._selectedDepartmentItems$
      .pipe(
        map((value) => {
          if (value.value!) {
            return value.value!;
          } else {
            return undefined;
          }
        })
      )

      .subscribe((value) => {
        if (value) {
          this.departmentItems.set([]);
          this.departmentItems.set(value!);

          let array = value.sort((a, b) => a.technicalName.localeCompare(b.technicalName));
          this.departmentItems.set(array);
        }
      });
  }

  ItemQuantityProjections = new FormGroup({
    itemId: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
    displayName: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
    description: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
    lotNumber: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
    isCurrent: new FormControl({ value: false, disabled: true }, { nonNullable: true }),
    isNew: new FormControl({ value: false, disabled: true }, { nonNullable: true }),
    warningThreshold: new FormControl({ value: 0, disabled: true }),
    criticalThreshold: new FormControl({ value: 0, disabled: true }),
    countPerShippingBox: new FormControl({ value: 0, disabled: true }),
    expiration: new FormControl({ value: new Date(), disabled: true }),
    departmentName: new FormControl({ value: '', disabled: true }),
    departmentId: new FormControl({ value: '', disabled: true }),
    isDeactive: new FormControl({ value: false, disabled: true }),
    currentQuantity: new FormControl({ value: 0, disabled: true }),
    lastReceived: new FormControl({ value: '', disabled: true }),
    lastUsed: new FormControl({ value: '', disabled: true }),
    itemType: new FormControl('', [Validators.required]),
    updateQuantity: new FormControl(0, [Validators.required, Validators.min(1)]),
  });

  updateItemsEvent: UpdateItemEvent | undefined;

  get selectedTypeLabel(): string {
    const type = this.ItemQuantityProjections.getRawValue().itemType;
    return type === 'ItemReceived' ? 'Item Received' : type === 'ItemUsed' ? 'Item Used' : '';
  }

  requestConfirmation(): void {
    if (this.ItemQuantityProjections.valid) {
      this.confirming.set(true);
    }
  }

  backToEdit(): void {
    this.confirming.set(false);
  }

  onSubmit() {
    var types = this.ItemQuantityProjections.getRawValue().itemType;
    var type = '';
    if (types === 'ItemReceived') {
      type = '1';
    } else if (types === 'ItemUsed') {
      type = '2';
    } else if (types === 'ItemAdjusted') {
      type = '3';
    }

    this.updateItemsEvent = {
      departmentId: this.ItemQuantityProjections.getRawValue().departmentId!,
      itemId: this.ItemQuantityProjections.getRawValue().itemId!,
      itemTypeUpdate: {
        type: type,
        metadata: {
          ItemId: this.ItemQuantityProjections.getRawValue().itemId!,
          Quantity: this.ItemQuantityProjections.getRawValue().updateQuantity!,
        },
      },
    };

    const url = `${environment.apiBaseUrl}/Departments/${this.updateItemsEvent.departmentId}/Items/${this.updateItemsEvent.itemId}/events`;
    console.log(url);
    this.http.post(url, this.updateItemsEvent.itemTypeUpdate).subscribe({
      next: (response) => {
        console.log('Item event updated successfully:', response);

        this.toastService.success('Item event recorded successfully.');
        this.modalService.dismissAll();
      },
      error: (error) => {
        console.error('Error updating item event:', error);

        this.toastService.error('Failed to record item event. Please try again.');
      },
    });
  }

  reload() {
    window.location.reload();
  }

  isExpired(expirationDate?: Date): boolean {
    return !!expirationDate && new Date(expirationDate) < new Date();
  }

  loadItemProjections(item: Item) {
    let href = item.links[0].href.split('/');
    let departmentGuidId = href[5];

    this.DataAccessService.getSingleDepartment(departmentGuidId)
      .pipe(
        map((value) => {
          return value.value!;
        }),
        tap((value: Department) => {
          if (value) {
            this.InventoryService.selectDepartment(value);
          }
        }),
        catchError((error) => {
          throw 'error up in the seletect departmetn' + error;
        }),
        //the inner observable gets called multiple times----POSSIBLE slight MEMORY LEAK
        // wait for quantities **after** department selection stabilizes

        switchMap(() => {
          return this.InventoryService.itemQuantities$.pipe(
            tap((value) => {
              if (value.value) {
                let itemProjections = value.value.find((value) => value.itemId === item.id);

                if (itemProjections) {
                  let formatlastUsed = this.datePipe.transform(
                    itemProjections.lastUsed,
                    'yyyy-MM-dd @ hh:mm'
                  );

                  let formatlastReceived = this.datePipe.transform(
                    itemProjections.lastReceived,
                    'yyyy-MM-dd @ hh:mm'
                  );

                  this.ItemQuantityProjections.patchValue({
                    ...itemProjections,
                    lastUsed: formatlastUsed ?? null,
                    lastReceived: formatlastReceived ?? null,
                  });

                  // this.ItemQuantityProjections.patchValue({
                  //   itemId: itemProjections.itemId,
                  //   displayName: itemProjections.displayName,
                  //   description: itemProjections.description,
                  //   lotNumber: itemProjections.lotNumber,
                  //   isCurrent: itemProjections.isCurrent,
                  //   isNew: itemProjections.isNew,
                  //   warningThreshold: itemProjections.warningThreshold,
                  //   criticalThreshold: itemProjections.criticalThreshold,
                  //   countPerShippingBox: itemProjections.countPerShippingBox,
                  //   expiration: itemProjections.expiration,
                  //   departmentName: itemProjections.departmentName,
                  //   departmentId: itemProjections.description,
                  //   isDeactive: itemProjections.isCurrent,
                  //   currentQuantity: itemProjections.currentQuantity,
                  //   lastReceived: itemProjections.lastReceived ?? null,

                  //   lastUsed: itemProjections.lastUsed ?? null,
                  // });
                }
              }
            }),
            take(1)
          );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
