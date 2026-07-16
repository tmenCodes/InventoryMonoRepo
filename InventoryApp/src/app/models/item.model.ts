import { HTTPMethod, ILinkRetriever, ItemRelationships } from "./link-retriever.interface";
import { Link } from "./link.model";

export class Item implements ILinkRetriever {    
    public technicalName: string;
    public displayName: string;
    public description: string;
    public lotNumber: string;
    public isCurrent: boolean;
    public isNew: boolean;
    public warning: number;
    public critical: number;
    public countPerShippingBox: number;
    public id: string;
    public links: Link[];
    public expirationDate?: Date;

    constructor(
        technicalName: string,
        displayName: string,
        description: string,
        lotNumber: string,
        isCurrent: boolean,
        isNew: boolean,
        warning: number,
        critical: number,
        countPerShippingBox: number,
        id: string,
        links: Link[],
        expirationDate?: Date,        
    ) {
        this.technicalName = technicalName;
        this.displayName = displayName;
        this.description = description;
        this.lotNumber = lotNumber;
        this.isCurrent = isCurrent;
        this.isNew = isNew;
        this.warning = warning;
        this.critical = critical;
        this.countPerShippingBox = countPerShippingBox;
        this.id = id;
        this.links = links;
        this.expirationDate = expirationDate;        
    }

    getLinkFor(relationship: ItemRelationships, method?: HTTPMethod | undefined): Link {
        return this.links.find((link: Link) => {
            if (method) {
                return link.rel === relationship && link.method === method;
            }
            return link.rel === relationship;
        })!;
    }
}