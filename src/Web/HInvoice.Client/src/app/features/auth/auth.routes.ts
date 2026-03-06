import { Routes } from '@angular/router';
import { guestGuard } from '@hfatura/core';

export const AUTH_ROUTES: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./login/login.component').then((m) => m.LoginComponent),
    canActivate: [guestGuard],
    title: 'Login | HInvoice',
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
];