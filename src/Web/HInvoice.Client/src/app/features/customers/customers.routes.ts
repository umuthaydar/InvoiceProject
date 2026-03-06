import { Routes } from '@angular/router';
import { authGuard, permissionGuard } from '../../core/auth/auth.guard';
import { CustomerFormComponent } from './customer-form/customer-form.component';
import { CustomerListComponent } from './customer-list/customer-list.component';

export const CUSTOMER_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { 
        path: '', 
        component: CustomerListComponent, 
        canActivate: [permissionGuard('customers.read')]
      },
      { 
        path: 'create', 
        component: CustomerFormComponent, 
        canActivate: [permissionGuard('customers.create')]
      },
      { 
        path: 'edit/:id', 
        component: CustomerFormComponent, 
        canActivate: [permissionGuard('customers.update')]
      },
    ],
  },
];
