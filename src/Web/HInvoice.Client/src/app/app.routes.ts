import { Routes } from '@angular/router';
import { authGuard, guestGuard, roleGuard } from './core';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  {
    path: 'auth',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./layout/auth-layout/auth-layout').then(m => m.AuthLayout),
    children: [
      {
        path: '',
        loadChildren: () =>
          import('./features/auth/auth.routes').then(m => m.AUTH_ROUTES),
      },
    ],
  },

  {
    path: 'errors',
    children: [
      {
        path: 'unauthorized',
        loadComponent: () =>
          import('./features/errors/unauthorized.component').then(
            m => m.UnauthorizedComponent
          ),
      },
    ],
  },

  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./layout/main-layout/main-layout').then(m => m.MainLayout),
    children: [
      {
        path: 'dashboard',
        canActivate: [roleGuard(['Admin', 'Viewer'])],
        loadComponent: () =>
          import('./features/dashboard/dashboard.component').then(
            m => m.DashboardComponent
          ),
      },

      {
        path: 'customers',
        canActivate: [roleGuard(['Admin', 'Viewer'])],
        loadChildren: () =>
          import('./features/customers/customers.routes').then(
            m => m.CUSTOMER_ROUTES
          ),
      },

      {
        path: 'invoices',
        canActivate: [roleGuard(['Admin', 'Viewer'])],
        loadChildren: () =>
          import('./features/invoices/invoices.routes').then(
            m => m.INVOICE_ROUTES
          ),
      },

      {
        path: 'roles',
        canActivate: [roleGuard(['Admin'])],
        loadChildren: () =>
          import('./features/roles/roles.routes').then(m => m.ROLE_ROUTES),
      },

      {
        path: 'users',
        canActivate: [roleGuard(['Admin'])],
        loadChildren: () =>
          import('./features/users/users.routes').then(m => m.USER_ROUTES),
      },

      {
        path: 'definitions',
        canActivate: [roleGuard(['Admin', 'Viewer'])],
        loadChildren: () =>
          import('./features/definitions/definitions.routes').then(
            m => m.DEFINITION_ROUTES
          ),
      },
    ],
  },

  { path: '**', redirectTo: 'dashboard' },
];
