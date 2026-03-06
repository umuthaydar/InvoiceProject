import { Routes } from '@angular/router';
import { InvoiceListComponent } from './invoice-list/invoice-list.component';
import { InvoiceFormComponent } from './invoice-form/invoice-form.component';
import { InvoiceDetailComponent } from './invoice-detail/invoice-detail.component';
import { InvoicePrintComponent } from './invoice-print/invoice-print.component';
import { authGuard, permissionGuard } from '@hfatura/core';

export const INVOICE_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { 
        path: '', 
        component: InvoiceListComponent, 
        canActivate: [permissionGuard('invoices.read')] 
      },
      { 
        path: 'create', 
        component: InvoiceFormComponent, 
        canActivate: [permissionGuard('invoices.create')] 
      },
      { 
        path: 'edit/:id', 
        component: InvoiceFormComponent, 
        canActivate: [permissionGuard('invoices.update')] 
      },
      { 
        path: ':id/detail', 
        component: InvoiceDetailComponent, 
        canActivate: [permissionGuard('invoices.read')] 
      },
      { 
        path: ':id/view', 
        component: InvoicePrintComponent, 
        canActivate: [permissionGuard('invoices.read')] 
      },
    ],
  },
];