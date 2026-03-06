import { Component, inject, computed } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { LayoutService } from '../../core/layout/layout.service';
import { MenuItem } from '../../core/layout/layout.model';
import { CommonModule } from '@angular/common';
import { SidebarComponent } from '../../shared/ui/sidebar/sidebar.component';
import { FooterComponent } from "@hfatura/shared/ui/footer/footer.component";
import { HeaderComponent } from "@hfatura/shared/ui/header/header.component";

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, SidebarComponent, FooterComponent, HeaderComponent],
  templateUrl: './main-layout.html'
})
export class MainLayout {
  private readonly authService = inject(AuthService);
  public readonly layoutService = inject(LayoutService);

  readonly user = this.authService.user;
  readonly currentYear = new Date().getFullYear();
  readonly isMobile = computed(() => window.innerWidth < 992);

  readonly appVersion = '1.0.0';

readonly menuItems: MenuItem[] = [
  { label: 'Dashboard', icon: 'bi bi-grid-1x2-fill', routerLink: '/dashboard' },
  
  { 
    label: 'Faturalar', 
    icon: 'bi bi-receipt-cutoff', 
    routerLink: '/invoices',
    permission: 'invoices.read'
  },
  { 
    label: 'Müşteriler', 
    icon: 'bi bi-person-lines-fill', 
    routerLink: '/customers',
    permission: 'customers.read' 
  },

  { 
    label: 'Tanımlamalar', 
    icon: 'bi bi-tags-fill', 
    permission: 'lookup.read',
    items: [
      { label: 'Ölçü Birimleri', icon: 'bi bi-rulers', routerLink: '/definitions/units' },
      { label: 'Para Birimleri', icon: 'bi bi-currency-exchange', routerLink: '/definitions/currencies' },
    ]
  },
  
  { 
    label: 'Ayarlar', 
    icon: 'bi bi-shield-lock-fill', 
    role: 'Admin',
    items: [
      { label: 'Kullanıcılar', icon: 'bi bi-people-fill', routerLink: '/users', permission: 'users.read' },
      { label: 'Rol ve İzinler', icon: 'bi bi-key-fill', routerLink: '/roles', role: 'Admin' }
    ]
  },
];

  logout(): void {
    this.authService.logout();
  }
}
