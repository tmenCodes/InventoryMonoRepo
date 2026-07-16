import { Routes } from '@angular/router';
import { Inventory } from './inventory/inventory';
import { Home } from './home/home';
import { Orders } from './orders/orders';

import { ModifyComponent } from './modify-component/modify-component';
import { Login } from './login/login';
import { CreateItems } from './create-items/create-items';
import { Archive } from './archive/archive';
import { SearchResults } from './search-results/search-results';
import { Recent } from './recent/recent';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
  { path: '', component: Home },

  { path: 'inventory', component: Inventory },
  { path: 'orders', component: Orders },
  { path: 'create', component: CreateItems },
  { path: 'modify', component: ModifyComponent },
  { path: 'login', component: Login },
  { path: 'search', component: SearchResults },

  { path: 'archive', component: Archive },
  { path: 'recent', component: Recent },
  { path: '**', component: NotFound },
];
