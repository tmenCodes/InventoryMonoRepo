import { Component, signal } from '@angular/core';
import { DataAccessService } from '../services/data-access.service';
import { InventoryService } from '../services/inventory.service';
import { Department } from '../models/department.model';
import { ItemQuantityProjection } from '../models/item-quantity-projection.model';

import { Observable, Subject, of, tap, switchMap, filter, map, take, last, takeUntil, BehaviorSubject } from 'rxjs';
import { Item } from '../models/item.model';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ItemNotificationProjection } from '../models/item-notification-projection.model';
import { EItemAdjustedReason, EItemEventType, ItemEvent } from '../models/item-event.model';
import { ItemId } from '../shared/item-id/item-id';

type SearchState = {
  status: 'idle' | 'loading' | 'found' | 'not-found';
  query?: string;
};

@Component({
  selector: 'app-orders',
  imports: [CommonModule, ReactiveFormsModule, ItemId],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders {
  constructor(
    private readonly DataAccessService: DataAccessService,
    private readonly InventoryService: InventoryService
  ) {
    this.SearchBar.valueChanges.pipe(takeUntil(this.destroy$)).subscribe((value) => {
      const trimmed = value?.trim() ?? '';
      if (value !== trimmed) {
        this.SearchBar.setValue(trimmed, { emitEvent: false });
      }
    });
  }

  private readonly destroy$ = new Subject<void>();

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  SearchBar = new FormControl('');

  searchState = signal<SearchState>({ status: 'idle' });

  itemquant$: BehaviorSubject<ItemQuantityProjection | null> =
    new BehaviorSubject<ItemQuantityProjection | null>(null);

  itemquantObserve: Observable<ItemQuantityProjection | null> = this.itemquant$.asObservable();

  itemId: string = '';
  displayName: string = '';
  expiration: string | undefined = '';
  departmentName: string = '';

  itemNotificationProjections?: string = '';
  imageUrl: string = '';
  ItemEvents = signal<ItemEvent[]>([]);

  readonly EItemEventType = EItemEventType;

  private resetDisplayedItem(): void {
    this.itemId = '';
    this.displayName = '';
    this.expiration = undefined;
    this.departmentName = '';
    this.imageUrl = '';
    this.itemNotificationProjections = undefined;
    this.ItemEvents.set([]);
    this.itemquant$.next(null);
  }

  SearchBarQuery(): void {
    const query = this.SearchBar.value?.trim();
    this.resetDisplayedItem();

    if (!query) {
      this.searchState.set({ status: 'idle' });
      return;
    }

    this.searchState.set({ status: 'loading', query });

    this.DataAccessService.searchItems(query, 'id')
      .pipe(last(), takeUntil(this.destroy$))
      .subscribe((state) => {
        const match = state.value?.[0];

        if (!match) {
          this.searchState.set({ status: 'not-found', query });
          return;
        }

        this.applyItem(match.item);
        this.loadItemQuantities(match.item, match.department);
        this.loadItemNotification(match.item, match.department);
        this.searchState.set({ status: 'found', query });
        this.SearchBar.reset();
      });
  }

  printItem(): void {
    window.print();
  }

  getAdjustmentReasonLabel(reason: EItemAdjustedReason): string {
    switch (reason) {
      case EItemAdjustedReason.ItemFound:
        return 'Item Found';
      case EItemAdjustedReason.ItemLostInLab:
        return 'Lost in Lab';
      case EItemAdjustedReason.ItemBrokenInLab:
        return 'Broken in Lab';
      case EItemAdjustedReason.ItemExpired:
        return 'Expired';
      case EItemAdjustedReason.ManufacturingDefect:
        return 'Manufacturing Defect';
      case EItemAdjustedReason.ShippingError:
        return 'Shipping Error';
      case EItemAdjustedReason.ConsistentQAFailures:
        return 'Consistent QA Failures';
      default:
        return 'Unknown';
    }
  }

  private applyItem(item: Item): void {
    this.itemId = item.id;
    this.displayName = item.displayName;
    this.expiration = item.expirationDate?.toString();
    this.imageUrl = this.DataAccessService.getItemBarCode(item);

    this.DataAccessService.getItemEvents(item)
      .pipe(takeUntil(this.destroy$))
      .subscribe((state) => {
        this.ItemEvents.set(state.value ?? []);
      });
  }

  private loadItemNotification(item: Item, department: Department): void {
    this.DataAccessService.getItemNotifications(department)
      .pipe(
        map((state) => state.value),
        filter((value): value is ItemNotificationProjection[] => Array.isArray(value)),
        take(1),
        takeUntil(this.destroy$)
      )
      .subscribe((notifications) => {
        this.itemNotificationProjections = notifications.find(
          (notification) => notification.itemId === item.id
        )?.notificationFullMessage;
      });
  }

  private loadItemQuantities(item: Item, department: Department): void {
    this.InventoryService.selectDepartment(department);

    this.InventoryService.itemQuantities$
      .pipe(
        tap((value) => {
          if (value.value) {
            const itemProjection = value.value.find((projection) => projection.itemId === item.id);

            if (itemProjection) {
              this.itemquant$.next(itemProjection);
              this.departmentName = itemProjection.departmentName;
            }
          }
        }),
        take(1),
        takeUntil(this.destroy$)
      )
      .subscribe();
  }
}
