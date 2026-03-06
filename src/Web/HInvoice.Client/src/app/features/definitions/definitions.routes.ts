import { Routes } from "@angular/router";
import { authGuard, permissionGuard } from "@hfatura/core";
import { UnitListComponent } from "./units/unit-list/unit-list.component";
import { UnitFormComponent } from "./units/unit-form/unit-form.component";
import { CurrencyListComponent } from "./currencies/currency-list/currency-list.component";
import { CurrencyFormComponent } from "./currencies/currency-form/currency-form.component";

export const DEFINITION_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      {
        path: 'units',
        canActivate: [permissionGuard('lookup.read')],
        children: [
          { path: '', component: UnitListComponent },
          { 
            path: 'create', 
            component: UnitFormComponent, 
            canActivate: [permissionGuard('lookup.create')] 
          },
        ],
      },
      {
        path: 'currencies',
        canActivate: [permissionGuard('lookup.read')],
        children: [
          { path: '', component: CurrencyListComponent },
          { 
            path: 'create', 
            component: CurrencyFormComponent, 
            canActivate: [permissionGuard('lookup.create')] 
          },
        ],
      },
    ],
  },
];