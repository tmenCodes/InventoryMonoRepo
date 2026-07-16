import { ChangeDetectorRef, Component, Inject, signal, computed } from '@angular/core';
import { NgbModal, NgbSlide } from '@ng-bootstrap/ng-bootstrap';
//import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { TemplateRef } from '@angular/core';
import { DataAccessService } from '../services/data-access.service';
import { InventoryService } from '../services/inventory.service';
import { HttpClient } from '@angular/common/http';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';

import { filter, takeUntil, map } from 'rxjs';
import { DatePipe } from '@angular/common';
import { Department } from '../models/department.model';
import { CommonModule } from '@angular/common';
import { OnDestroy } from '@angular/core';
import { Subject } from 'rxjs';
import { Item } from '../models/item.model';
import { ItemId } from '../shared/item-id/item-id';
import { ToastService } from '../shared/toast/toast.service';
import {
  AbstractControl,
  Form,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
  ValidatorFn,
} from '@angular/forms';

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
  selector: 'app-modify-component',
  imports: [CommonModule, ReactiveFormsModule, NgbDropdownModule, ItemId],
  providers: [DatePipe],
  templateUrl: './modify-component.html',
  styleUrl: './modify-component.css',
})
export class ModifyComponent implements OnDestroy {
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
  departmentItemsArray: Item[] = [];
  isLoading = signal(true);
  hasError = signal(false);
  dropDownMenuSignal = signal<Department[]>([]);
  dropDownMenuItems: Department[] = [];

  readonly pageSize = 10;
  currentPage = signal(1);
  totalPages = computed(() => Math.max(1, Math.ceil(this.departmentItems().length / this.pageSize)));
  pagedItems = computed(() => {
    const start = (this.currentPage() - 1) * this.pageSize;
    return this.departmentItems().slice(start, start + this.pageSize);
  });

  displaydepartmentName: string = 'All Items';
  showModal: boolean = false;
  departmentId: string = '';

  ngOnInit() {
    this.loadDropdownDepartments();
    this.loadAllDepartmentItems();
  }

  confirming = signal(false);

  open(content: TemplateRef<any>, item: Item) {
    //the deparmtent id is here

    this.departmentId = item.links[0].href.split('/')[5];
    // console.log(item.links[0].href.split('/')[5]);

    this.ItemDTO.patchValue({ ...item });
    console.log(this.ItemDTO.getRawValue());
    this.confirming.set(false);

    this.modalService.open(content, {
      centered: true,
      size: 'lg',
    });
  }

  requestConfirmation(): void {
    if (this.ItemDTO.valid) {
      this.confirming.set(true);
    }
  }

  backToEdit(): void {
    this.confirming.set(false);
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
          this.departmentItems.set(state.value);
          this.currentPage.set(1);
        }
      });
  }

  previousPage(): void {
    this.currentPage.update((page) => Math.max(1, page - 1));
  }

  nextPage(): void {
    this.currentPage.update((page) => Math.min(this.totalPages(), page + 1));
  }

  choiceofDepartment(department: Department) {
    //  console.log(department.id);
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

          let array = value.sort((a, b) => a.technicalName.localeCompare(b.technicalName));
          this.departmentItems.set(array);
          this.currentPage.set(1);
        }
      });
  }

  ItemDTO = new FormGroup(
    {
      id: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
      displayName: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
      technicalName: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
      description: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
      lotNumber: new FormControl({ value: '', disabled: true }, { nonNullable: true }),
      isCurrent: new FormControl({ value: false, disabled: false }, { nonNullable: true }),
      isNew: new FormControl({ value: false, disabled: false }, { nonNullable: true }),
      warning: new FormControl({ value: 0, disabled: false }),
      critical: new FormControl({ value: 0, disabled: false }),
      countPerShippingBox: new FormControl({ value: 0, disabled: false }),
      expirationdate: new FormControl({ value: new Date(), disabled: true }),
      // departmentName: new FormControl({ value: '', disabled: true }),
      // departmentId: new FormControl({ value: '', disabled: true }),
    },
    { validators: this.thresholdOrderValidator() }
  );

  // The dashboard treats critical as the more urgent, lower-stock tier
  // (currentQuantity <= criticalThreshold fires before <= warningThreshold),
  // so a critical value above the warning value would break that ordering.
  private thresholdOrderValidator(): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
      const warning = group.get('warning')?.value;
      const critical = group.get('critical')?.value;

      if (warning == null || critical == null) {
        return null;
      }

      return critical > warning ? { thresholdOrder: true } : null;
    };
  }

  updateItemsEvent: UpdateItemEvent | undefined;

  onSubmit(modal: any) {
    // console.log(this.ItemDTO.getRawValue());
    this.DataAccessService.updateItemandItemProjections(
      this.departmentId,
      this.ItemDTO.getRawValue()
    ).subscribe({
      next: (val) => {
        console.log('the value from the var');
        console.log(val);
        this.departmentItems.update((items) =>
          items.map((item) => {
            //load all the current values of item from the database
            if (item.id === val.id) {
              const updated = new Item(
                item.technicalName,
                item.displayName,
                item.description,
                item.lotNumber,
                item.isCurrent,
                item.isNew,
                item.warning,
                item.critical,
                item.countPerShippingBox,
                item.id,
                item.links,
                item.expirationDate
              );
              Object.assign(updated, item);

              //update the values form the form (only the values that can be updated)
              updated.countPerShippingBox = val.countPerShippingBox;
              updated.critical = val.par.critical;
              updated.warning = val.par.warning;
              updated.isCurrent = val.lotNumber.isCurrent;
              updated.isNew = val.lotNumber.isNew;

              return updated;
            }
            return item;
          })
        );

        this.toastService.success('Item updated successfully.');
        modal.close('form was submitted sucesfully');
      },
      error: (error) => {
        console.error('Error updating item:', error);

        this.toastService.error('Failed to update item. Please try again.');
      },
    });
  }

  reload() {
    window.location.reload();
  }

  isExpired(expirationDate?: Date): boolean {
    return !!expirationDate && new Date(expirationDate) < new Date();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
