import { DepartmentRelationships, ILinkRetriever } from './link-retriever.interface';
import { Link } from './link.model';

export class Department implements ILinkRetriever {
  public id: string;
  public technicalName: string;
  public displayName: string;
  public links: Link[];

  //hard coded-replace this
  static defaultDepartment: any = {
    id: '9d2fbeac-d014-4710-b39c-9f3e5611d6f7',
    technicalName: 'Chemistry',
    displayName: 'Chemistry',
    links: [
      {
        rel: 'self',
        //  href:"https://inventory.tonymdesigns.com/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7",
        // href:"https://172.178.112.114:8081/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7",
        href: 'https://localhost:7241/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7',
        method: 'GET',
      },
      {
        rel: 'items',
        // href:"https://inventory.tonymdesigns.com/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/Items",
        // href:"https://172.178.112.114:8081/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/Items",
        href: 'https://localhost:7241/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/Items',
        method: 'GET',
      },
      {
        rel: 'itemquantities',
        //  href:"https://inventory.tonymdesigns.com/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemsQuantities",
        //   href:"https://172.178.112.114:8081/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemQuantities",
        href: 'https://localhost:7241/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemQuantities',
        method: 'GET',
      },
      {
        rel: 'itemnotifications',
        //  href:"https://inventory.tonymdesigns.com/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemNotifications",
        //        href:"https://172.178.112.114:8081/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemNotifications",
        href: 'https://localhost:7241/api/Departments/9d2fbeac-d014-4710-b39c-9f3e5611d6f7/ItemNotifications',
        method: 'GET',
      },
    ],
  };

  constructor(id: string, technicalName: string, displayName: string, links: Link[]) {
    this.id = id;
    this.technicalName = technicalName;
    this.displayName = displayName;
    this.links = links;
  }

  // public defaultDepartment: any = {
  //   id: "",
  //   technicalName: "",
  //   displayName: "",
  //   links: []
  // }

  static getLoadingDefault(): Department {
    return new Department('', '', 'loading', []);
  }

  static getLoadingFailed(): Department {
    return new Department('', '', 'Failed to Load', []);
  }

  //make this into a static method because sometimes we can get wonky errors when using instance methods from json objects
  getLinkFor(relationship: DepartmentRelationships): Link {
    // console.log(this.links.find((link: Link) => link.rel === relationship)!);
    return this.links.find((link: Link) => link.rel === relationship)!;
  }
}
