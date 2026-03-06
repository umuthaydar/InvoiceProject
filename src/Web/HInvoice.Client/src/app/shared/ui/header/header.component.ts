import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { LayoutService } from '../../../core/layout/layout.service';
import { AuthService } from '@hfatura/core';
import { HasPermissionDirective } from '@hfatura/shared/directives';

@Component({
  selector: 'h-header',
  standalone: true,
  imports: [CommonModule, RouterModule, HasPermissionDirective],
  templateUrl: './header.component.html',
  styles: [`
    .hover-overlay:hover { background-color: rgba(255, 255, 255, 0.1) !important; }
    .fs-7 { font-size: 0.85rem; }
  `]
})
export class HeaderComponent {
  public layoutService = inject(LayoutService);
  private authService = inject(AuthService);

  readonly user = this.authService.user;
  
  readonly userInitials = computed(() => {
    const name = this.user()?.fullName;
    if (!name) return 'U';
    return name.split(' ').map(n => n[0]).join('').toUpperCase().slice(0, 2);
  });

  onLogout() {
    this.authService.logout();
  }
}