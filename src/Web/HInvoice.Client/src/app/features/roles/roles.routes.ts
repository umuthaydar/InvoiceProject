import { Routes } from '@angular/router';
import { RoleListComponent } from './role-list/role-list.component';
import { authGuard } from '@hfatura/core';

export const ROLE_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    component: RoleListComponent,
    title: 'Roles | HInvoice',
  },
];
