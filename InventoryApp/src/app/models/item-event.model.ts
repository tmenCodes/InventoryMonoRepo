export enum EItemEventType {
    ItemReceived = 1,
    ItemUsed = 2,
    ItemAdjusted = 3
}

export enum EItemAdjustedReason {
    ItemFound = 1,
    ItemLostInLab = 2,
    ItemBrokenInLab = 3,
    ItemExpired = 4,
    ManufacturingDefect = 5,
    ShippingError = 6,
    ConsistentQAFailures = 7
}

export interface IItemReceivedMetadata {
    quantity: number;
    itemId: string;
}

export interface IItemUsedMetadata {
    quantity: number;
    itemId: string;
}

export interface IItemAdjustedMetadata {
    quantity: number;
    itemId: string;
    reason: EItemAdjustedReason
}

export type Metadata = IItemReceivedMetadata | IItemUsedMetadata | IItemAdjustedMetadata;

export class ItemEvent {
    public type!: EItemEventType;
    public timestamp!: Date;
    public metadata!: Metadata
}