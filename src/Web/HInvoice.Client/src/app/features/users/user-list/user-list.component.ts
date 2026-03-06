import { Component, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserService } from '../user.service';
import { UserListItem } from '../user.model';
import { UserFormComponent } from '../user-form/user-form.component';
import { TableCellDirective, TableColumn, TableComponent, HasPermissionDirective } from '@hfatura/shared';
import { PaginatedList } from '@hfatura/core/models/pagination.model';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { AuthService } from '@hfatura/core';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, TableComponent, TableCellDirective, UserFormComponent, RouterModule, HasPermissionDirective],
  templateUrl: './user-list.component.html',
})
export class UserListComponent {
  private readonly userService = inject(UserService);
  private readonly toastr = inject(ToastrService);
  private readonly authService = inject(AuthService);

  readonly isModalOpen = signal(false);
  readonly selectedUserForEdit = signal<UserListItem | null>(null);
  readonly isLoading = signal(false);
  readonly result = signal<PaginatedList<UserListItem> | null>(null);
  readonly togglingId = signal<string | null>(null);
  readonly deletingId = signal<string | null>(null);

  readonly currentPage = signal(1);
  readonly pageSize = 10;

  readonly columns: TableColumn[] = [
    { key: 'userName', label: 'Kullanıcı Adı' },
    { key: 'fullName', label: 'Ad Soyad' },
    { key: 'email', label: 'E-posta' },
    { key: 'status', label: 'Durum' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  readonly items = computed(() => this.result()?.items ?? []);
  readonly totalPages = computed(() => this.result()?.totalPages ?? 1);

  constructor() {
    effect(() => {
      this.load(this.currentPage());
    });
  }

  load(page: number): void {
    this.isLoading.set(true);
    this.userService.getAll({ pageNumber: page, pageSize: this.pageSize }).subscribe({
      next: (data) => {
        this.result.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  toggleStatus(user: UserListItem): void {
    if (user.systemGenerated) {
      this.toastr.warning('Sistem kayıtlarının durumu değiştirilemez.', 'Erişim Engellendi');
      return;
    }

    if (this.authService.user()?.roles === 'viewer') {
      this.toastr.warning('Viewer rolündeki kullanıcılar durum değiştirme işlemi yapamaz.', 'Erişim Engellendi');
      return;
    }

    this.togglingId.set(user.userId);
    this.userService.toggleStatus(user.userId, !user.isActive).subscribe({
      next: () => {
        this.result.update(r => r ? {
          ...r,
          items: r.items.map(u => u.userId === user.userId ? { ...u, isActive: !u.isActive } : u),
        } : r);
        this.toastr.success('Durum başarıyla güncellendi.');
        this.togglingId.set(null);
      },
      error: () => this.togglingId.set(null)
    });
  }

  async onDelete(user: UserListItem): Promise<void> {
    if (user.systemGenerated) {
      this.toastr.warning('Sistem kayıtları silinemez.', 'Erişim Engellendi');
      return;
    }

    if (this.authService.user()?.roles === 'viewer') {
      this.toastr.warning('Viewer rolündeki kullanıcılar silme işlemi yapamaz.', 'Erişim Engellendi');
      return;
    }

    const res = await Swal.fire({
      title: 'Kullanıcıyı Sil?',
      text: `${user.fullName} tamamen kaldırılacak. Bu işlem geri alınamaz!`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false
    });

    if (res.isConfirmed) {
      this.deletingId.set(user.userId);
      this.userService.delete(user.userId).subscribe({
        next: () => {
          this.result.update(r => r ? { ...r, items: r.items.filter(u => u.userId !== user.userId) } : r);
          this.toastr.success('Kullanıcı başarıyla silindi.');
          this.deletingId.set(null);
        },
        error: () => this.deletingId.set(null)
      });
    }
  }

  openCreateModal(): void {
    if (this.authService.user()?.roles === 'viewer') {
      this.toastr.warning('Viewer rolündeki kullanıcılar oluşturma işlemi yapamaz.', 'Erişim Engellendi');
      return;
    }
    this.selectedUserForEdit.set(null);
    this.isModalOpen.set(true);
  }

  openEditModal(user: UserListItem): void {
    if (user.systemGenerated) {
      this.toastr.warning('Sistem kayıtları güncellenemez.', 'Erişim Engellendi');
      return;
    }
    if (this.authService.user()?.roles === 'viewer') {
      this.toastr.warning('Viewer rolündeki kullanıcılar güncelleme işlemi yapamaz.', 'Erişim Engellendi');
      return;
    }
    this.selectedUserForEdit.set(user);
    this.isModalOpen.set(true);
  }

  onUserSaved(): void {
    this.isModalOpen.set(false);
    this.load(this.currentPage());
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.selectedUserForEdit.set(null);
  }
}
