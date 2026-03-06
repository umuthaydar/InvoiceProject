import { Routes } from '@angular/router';
import { UserListComponent } from './user-list/user-list.component';
import { UserDetailComponent } from './user-detail/user-detail.component';
import { authGuard, permissionGuard } from '@hfatura/core';

export const USER_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: '', component: UserListComponent, canActivate: [permissionGuard('users.read')]  },
      { path: ':id', component: UserDetailComponent, canActivate: [permissionGuard('users.read')]  },
    ],
  },
];
