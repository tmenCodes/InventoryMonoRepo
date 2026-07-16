export enum NotificationTypes {
    ItemExpired = 1,
    ItemQuantityWarning = 2,
    ItemQuantityCritical = 3
}

export class ItemNotificationProjection {
    public itemId: string;
    public departmentId: string;
    public displayName: string;
    public lotNumber: string;
    public isCurrent: boolean;
    public isNew: boolean;
    public isDeactive: boolean;
    public isWarning: boolean;
    public critical: number;
    public expiration: Date;
    public notificationType: NotificationTypes;
    public notificationPreviewMessage: string;
    public notificationFullMessage: string; 

    constructor(
        itemId: string,
        departmentId: string,
        displayName: string,
        lotNumber: string,
        isCurrent: boolean,
        isNew: boolean,
        isDeactive: boolean,
        isWarning: boolean,
        critical: number,
        expiration: Date,
        notificadtionType: NotificationTypes,
        notificationPreviewMessage: string,
        notificationFullMessage: string
    ) {
        this.itemId = itemId;
        this.departmentId = departmentId;
        this.displayName = displayName;
        this.lotNumber = lotNumber;
        this.isCurrent = isCurrent;
        this.isNew = isNew;
        this.isDeactive = isDeactive;
        this.isWarning = isWarning;
        this.critical = critical;
        this.expiration = expiration;
        this.notificationType = notificadtionType;
        this.notificationPreviewMessage = notificationPreviewMessage;
        this.notificationFullMessage = notificationFullMessage;
    }
}