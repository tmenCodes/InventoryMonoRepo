import { Link } from './link.model';

export type HTTPMethod = 'GET' | 'POST';
export type EntityRelationships = DepartmentRelationships | ItemRelationships;
export type DepartmentRelationships = 'self' | 'items' | 'itemquantities';
export type ItemRelationships = 'self' | 'barcode' | 'events';

export interface ILinkRetriever {
  links: Link[];

  getLinkFor(relationship: EntityRelationships, method?: HTTPMethod): Link | null;
}
