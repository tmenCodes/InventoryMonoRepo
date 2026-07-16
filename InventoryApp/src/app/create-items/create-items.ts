import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import {
  FormGroup,
  FormControl,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { Department } from '../models/department.model';
import { DataAccessService } from '../services/data-access.service';
import { Subject, switchMap, takeUntil } from 'rxjs';
import { ModalDismissReasons, NgbModal } from '@ng-bootstrap/ng-bootstrap/modal';
import { inject, TemplateRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-create-items',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './create-items.html',
  styleUrl: './create-items.css',
})
export class CreateItems implements OnInit, OnDestroy {
  constructor(
    private dataAccessService: DataAccessService,
    private router: Router
  ) {}

  private readonly destroy$ = new Subject<void>();

  ngOnInit(): void {
    this.dataAccessService
      .getDepartments()
      .pipe(takeUntil(this.destroy$))
      .subscribe((state) => {
        this.departments.set(state.value ?? []);
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  departments = signal<Department[]>([]);
  isSubmitting = signal(false);
  submitError = signal<string | null>(null);
  lastCreatedItemName = signal<string>('');

  // Feeds the date input's `min` attribute so the native calendar picker
  // disables days before today instead of only catching it on submit.
  readonly minDate = this.todayDateString();

  ItemForm = new FormGroup(
    {
      technicalName: new FormControl('', Validators.required),
      displayName: new FormControl('', Validators.required),
      departmentId: new FormControl('', Validators.required),
      itemDescription: new FormControl('', Validators.required),
      lotNumber: new FormControl('', [Validators.required]),
      isCurrent: new FormControl(true),
      isNew: new FormControl(true),
      currentAmount: new FormControl(0, [Validators.required, Validators.min(1)]),
      warning: new FormControl(0, [Validators.required, Validators.min(1)]),
      critical: new FormControl(0, [Validators.required, Validators.min(1)]),
      countPerShippingBox: new FormControl(0, [Validators.required, Validators.min(1)]),
      expirationDate: new FormControl<string | null>(null, [
        Validators.required,
        this.futureDateValidator(),
      ]),
    },
    { validators: this.thresholdOrderValidator() }
  );

  onSubmit(content: TemplateRef<any>) {
    const department = this.departments().find(
      (dept) => dept.id === this.ItemForm.get('departmentId')?.value
    );

    if (!department) {
      this.submitError.set('Select a valid department before creating the item.');
      return;
    }

    const item = {
      id: '00000000-0000-0000-0000-000000000000',
      technicalName: this.ItemForm.get('technicalName')?.value,
      displayName: this.ItemForm.get('displayName')?.value,
      description: this.ItemForm.get('itemDescription')?.value,
      lotNumber: this.ItemForm.get('lotNumber')?.value,
      isCurrent: this.ItemForm.get('isCurrent')?.value,
      isNew: this.ItemForm.get('isNew')?.value,
      warning: this.ItemForm.get('warning')?.value,
      critical: this.ItemForm.get('critical')?.value,
      countPerShippingBox: this.ItemForm.get('countPerShippingBox')?.value,
      expirationDate: this.ItemForm.get('expirationDate')?.value,
    };

    const itemQuantityProjection = {
      itemId: '00000000-0000-0000-0000-000000000000',
      displayName: this.ItemForm.get('displayName')?.value,
      description: this.ItemForm.get('itemDescription')?.value,
      lotNumber: this.ItemForm.get('lotNumber')?.value,
      isCurrent: this.ItemForm.get('isCurrent')?.value,
      isNew: this.ItemForm.get('isNew')?.value,
      warningThreshold: this.ItemForm.get('warning')?.value,
      criticalThreshold: this.ItemForm.get('critical')?.value,
      countPerShippingBox: this.ItemForm.get('countPerShippingBox')?.value,
      expiration: this.ItemForm.get('expirationDate')?.value,
      departmentName: department.displayName,
      departmentId: department.id,
      isDeactive: false,
      currentQuantity: this.ItemForm.get('currentAmount')?.value,
      lastReceived: undefined,
      lastUsed: undefined,
    };

    this.isSubmitting.set(true);
    this.submitError.set(null);

    this.dataAccessService
      .createItem(department.id, item)
      .pipe(
        switchMap((createdItem: any) => {
          itemQuantityProjection.itemId = createdItem.id;
          return this.dataAccessService.createItemQuantityProjection(
            department.id,
            itemQuantityProjection
          );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.lastCreatedItemName.set(item.displayName ?? '');
          this.open(content);
          this.ItemForm.reset({
            isNew: true,
            isCurrent: true,
            currentAmount: 0,
            warning: 0,
            critical: 0,
            countPerShippingBox: 0,
          });
        },
        error: () => {
          this.isSubmitting.set(false);
          this.submitError.set('Failed to create item. Please try again.');
        },
      });
  }

  private modalService = inject(NgbModal);
  closeResult = signal<string>('');

  open(content: TemplateRef<any>) {
    this.modalService.open(content, { ariaLabelledBy: 'modal-basic-title' }).result.then(
      (result) => {
        this.closeResult.set(`Closed with: ${result}`);
      },
      (reason) => {
        this.closeResult.set(`Dismissed ${this.getDismissReason(reason)}`);
      }
    );
  }

  viewInventory(): void {
    this.modalService.dismissAll();
    this.router.navigate(['/inventory']);
  }

  // Central Time "today" as YYYY-MM-DD, via Intl so CST/CDT is handled
  // automatically instead of a hardcoded UTC offset. Both the calendar's
  // `min` and the submit-time validator compare against this single value.
  private todayDateString(): string {
    const parts = new Intl.DateTimeFormat('en-US', {
      timeZone: 'America/Chicago',
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    }).formatToParts(new Date());

    const part = (type: string) => parts.find((p) => p.type === type)!.value;
    return `${part('year')}-${part('month')}-${part('day')}`;
  }

  // The dashboard treats critical as the more urgent, lower-stock tier
  // (currentQuantity <= criticalThreshold fires before <= warningThreshold),
  // so a critical value above the warning value would break that ordering.
  thresholdOrderValidator(): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
      const warning = group.get('warning')?.value;
      const critical = group.get('critical')?.value;

      if (warning == null || critical == null) {
        return null;
      }

      return critical > warning ? { thresholdOrder: true } : null;
    };
  }

  futureDateValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.value) {
        return null; // Don't validate empty values, use 'required' validator for that
      }

      // Plain YYYY-MM-DD strings compare lexically in date order, so no
      // Date object/timezone arithmetic is needed here.
      if (control.value < this.todayDateString()) {
        // Return an error object if the date is in the past
        return { pastDate: { value: control.value } };
      }

      return null; // Return null if validation passes
    };
  }

  private getDismissReason(reason: any): string {
    switch (reason) {
      case ModalDismissReasons.ESC:
        return 'by pressing ESC';
      case ModalDismissReasons.BACKDROP_CLICK:
        return 'by clicking on a backdrop';
      default:
        return `with: ${reason}`;
    }
  }
}
