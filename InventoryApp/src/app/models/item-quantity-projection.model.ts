export class ItemQuantityProjection {
    public itemId!: string; 
    public displayName!: string;
    public description!: string;
    public lotNumber!: string;
    public isCurrent!: boolean;
    public isNew!: boolean;
    public warningThreshold!: number;
    public criticalThreshold!: number;
    public countPerShippingBox!: number;
    public expiration!: Date;
    public departmentName!: string;
    public departmentId!: string;
    public isDeactive!: boolean;
    public currentQuantity!: number;
    public lastUsed?: Date;
    public lastReceived?: Date;

    public ItemQuantityProjection(
        itemId: string,
        displayName: string,
        description: string,
        lotNumber: string,
        isCurrent: boolean,
        isNew: boolean,
        warningThreshold: number,
        criticalThreshold: number,
        countPerShippingBox: number,
        expiration: Date,
        departmentName: string,
        departmentId: string,
        isDeactive: boolean,
        currentQuantity: number,
        lastReceived?: Date,
        lastUsed?: Date,        
    ) {
        this.itemId = itemId;
        this.displayName = displayName;
        this.description = description;
        this.lotNumber = lotNumber;
        this.isCurrent = isCurrent;
        this.isNew = isNew;
        this.warningThreshold = warningThreshold;
        this.criticalThreshold = criticalThreshold;
        this.countPerShippingBox = countPerShippingBox;
        this.expiration = expiration;
        this.departmentName = departmentName;
        this.departmentId = departmentId;
        this.isDeactive = isDeactive;
        this.currentQuantity = currentQuantity;
        this.lastUsed = lastUsed;
        this.lastReceived = lastReceived;        
    }
}