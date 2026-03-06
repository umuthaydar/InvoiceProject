import { Component, inject, signal, computed, effect, DestroyRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged, finalize } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CustomerService } from '../customer.service';
import { Customer } from '../customer.model';
import { TableComponent, TableCellDirective, TableColumn, HasPermissionDirective } from '@hfatura/shared';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { PaginatedList } from '@hfatura/core/models/pagination.model';
import { AuthService } from '@hfatura/core';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  imports: [
    RouterLink,
    CommonModule,
    TableComponent,
    TableCellDirective,
    HasPermissionDirective
  ],
  templateUrl: './customer-list.component.html',
})
export class CustomerListComponent {
  private readonly customerService = inject(CustomerService);
  private readonly toastr = inject(ToastrService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly searchSubject = new Subject<string>();

  readonly isLoading = signal(false);
  readonly result = signal<PaginatedList<Customer> | null>(null);
  readonly deletingId = signal<string | null>(null);

  readonly pageNumber = signal(1);
  readonly pageSize = 10;
  readonly search = signal('');

  readonly items = computed(() => this.result()?.items ?? []);
  readonly totalPages = computed(() => this.result()?.totalPages ?? 1);
  readonly totalCount = computed(() => this.result()?.totalCount ?? 0);
  readonly hasPrev = computed(() => this.result()?.hasPreviousPage ?? false);
  readonly hasNext = computed(() => this.result()?.hasNextPage ?? false);

  readonly columns: TableColumn[] = [
    { key: 'title', label: 'Müşteri Ünvanı' },
    { key: 'taxNumber', label: 'Vergi No / VKN' },
    { key: 'email', label: 'E-posta' },
    { key: 'createdAt', label: 'Kayıt Tarihi' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  constructor() {
    this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(val => {
      this.pageNumber.set(1);
      this.search.set(val);
    });

    effect(() => this.load(this.pageNumber(), this.search()));
  }

  load(page: number, searchText: string): void {
    this.isLoading.set(true);
    this.customerService
      .getAll({ pageNumber: page, pageSize: this.pageSize, searchText: searchText || undefined })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: res => this.result.set(res),
        error: () => this.toastr.error('Müşteriler yüklenirken bir hata oluştu.')
      });
  }

  onInputChange(val: string): void {
    this.searchSubject.next(val);
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages()) return;
    this.pageNumber.set(page);
  }

  async onDelete(customer: Customer): Promise<void> {
    if (!this.auth.hasPermission('customers.delete')) {
      this.toastr.error('Bu müşteriyi silme yetkiniz bulunmuyor.', 'Yetki Engeli');
      return;
    }

    const res = await Swal.fire({
      title: 'Müşteriyi Sil?',
      text: `${customer.title} silinecek. Bu müşteriye ait faturalar etkilenebilir!`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false,
    });

    if (!res.isConfirmed) return;

    this.deletingId.set(customer.id);
    this.customerService.delete(customer.id).subscribe({
      next: () => {
        this.toastr.success('Müşteri başarıyla silindi.');
        this.load(this.pageNumber(), this.search());
        this.deletingId.set(null);
      },
      error: () => this.deletingId.set(null)
    });
  }
}
