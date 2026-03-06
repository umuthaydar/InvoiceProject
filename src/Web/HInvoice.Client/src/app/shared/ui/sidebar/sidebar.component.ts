import { Component, computed, inject, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { LayoutService } from '../../../core/layout/layout.service';
import { MenuItem } from '../../../core/layout/layout.model';
import { AuthService } from '../../../core/auth/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'h-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
})
export class SidebarComponent {
  public layoutService = inject(LayoutService);
  private auth = inject(AuthService);

  readonly menuItems = input.required<MenuItem[]>();

  readonly isMobile = computed(() => window.innerWidth < 992);

  readonly filteredMenuItems = computed(() => {
    return this.filterItems(this.menuItems());
  });

  private filterItems(items: MenuItem[]): MenuItem[] {
    return items
      .filter(item => {
        if (item.role) {
          const roles = Array.isArray(item.role) ? item.role : [item.role];
          if (!this.auth.hasAnyRole(roles)) return false;
        }

        if (item.permission) {
          const perms = Array.isArray(item.permission) ? item.permission : [item.permission];
          if (!this.auth.hasAnyPermission(perms)) return false;
        }

        return true;
      })
      .map(item => {
        if (item.items && item.items.length > 0) {
          return { ...item, items: this.filterItems(item.items) };
        }
        return item;
      })
      .filter(item => !item.items || item.items.length > 0 || !item.routerLink);
  }

  toggleMenuItem(item: MenuItem) {
    if (item.items && item.items.length > 0) {
      item.expanded = !item.expanded;
    }
  }
}