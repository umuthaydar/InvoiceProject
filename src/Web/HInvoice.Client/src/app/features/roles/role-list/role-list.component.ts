import { Component, inject, signal, computed, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RoleService } from '../role.service';
import { Role } from '../role.model';
import { finalize } from 'rxjs/operators';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { TableCellDirective, TableColumn, TableComponent } from '@hfatura/shared';
import { PaginatedList } from '@hfatura/core/models/pagination.model';
import { RouterModule } from '@angular/router';

interface ModulePermissions {
  name: string;
  perms: Record<string, boolean>;
}

@Component({
  selector: 'app-role-list',
  standalone: true,
  imports: [CommonModule, TableComponent, TableCellDirective, RouterModule],
  templateUrl: './role-list.component.html',
})
export class RoleListComponent {
  private readonly roleService = inject(RoleService);
  private readonly toastr = inject(ToastrService);

  readonly isLoading = signal(false);
  readonly result = signal<PaginatedList<Role> | null>(null);
  readonly selectedRole = signal<Role | null>(null);
  readonly deletingId = signal<string | null>(null);
  
  readonly currentPage = signal(1);
  readonly pageSize = 10;

  readonly items = computed(() => this.result()?.items ?? []);
  readonly totalPages = computed(() => this.result()?.totalPages ?? 1);

  readonly columns: TableColumn[] = [
    { key: 'name', label: 'Rol Adı' },
    { key: 'description', label: 'Açıklama' },
    { key: 'permissions', label: 'Yetki Özeti' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  private readonly MODULES = [
    { key: 'invoices', label: 'Faturalar' },
    { key: 'customers', label: 'Müşteriler' },
    { key: 'lookup', label: 'Tanımlamalar' },
    { key: 'users', label: 'Kullanıcılar' },
    { key: 'roles', label: 'Roller' },
  ];

  private readonly ACTIONS = ['read', 'create', 'update', 'delete'];

  readonly groupedModules = computed<ModulePermissions[]>(() => {
    const role = this.selectedRole();
    if (!role) return [];

    return this.MODULES.map(m => {
      const perms = this.emptyPermissions();
      (role.permissions ?? []).forEach(p => {
        const parts = (p.claimValue ?? '').split('.');
        if (parts.length === 2 && parts[0] === m.key) {
          perms[parts[1]] = true;
        }
      });
      return { name: m.label, perms };
    });
  });

  constructor() {
    effect(() => this.load(this.currentPage()));
  }

  load(page: number): void {
    this.isLoading.set(true);
    this.roleService.getAll({ pageNumber: page, pageSize: this.pageSize })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: data => this.result.set(data),
        error: () => {}
      });
  }

  async onDelete(role: Role): Promise<void> {
    const confirm = await Swal.fire({
      title: 'Rolü Sil?',
      text: `${role.name} rolünü silmek istediğinize emin misiniz? Bu role sahip kullanıcılar yetkisiz kalabilir!`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false
    });

    if (!confirm.isConfirmed) return;

    this.deletingId.set(role.id);
    this.roleService.delete(role.id).subscribe({
      next: () => {
        this.toastr.success('Rol başarıyla silindi.');
        this.result.update(r => r ? { ...r, items: r.items.filter(x => x.id !== role.id) } : r);
        this.deletingId.set(null);
      },
      error: () => this.deletingId.set(null)
    });
  }

  openDetails(role: Role): void { this.selectedRole.set(role); }
  closeDetails(): void { this.selectedRole.set(null); }

  private emptyPermissions(): Record<string, boolean> {
    return Object.fromEntries(this.ACTIONS.map(a => [a, false]));
  }
}