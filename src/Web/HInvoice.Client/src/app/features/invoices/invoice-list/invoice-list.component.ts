import { Component, inject, signal, computed, effect, DestroyRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged, finalize } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { InvoiceService } from '../invoice.service';
import { Invoice } from '../invoice.model';
import { PaginatedList } from '@hfatura/core/models/pagination.model';
import { TableComponent, TableCellDirective, TableColumn, HasPermissionDirective } from '@hfatura/shared';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '@hfatura/core';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-invoice-list',
  standalone: true,
  imports: [RouterLink, CommonModule, TableComponent, TableCellDirective, HasPermissionDirective],
  templateUrl: './invoice-list.component.html',
})
export class InvoiceListComponent {
  private readonly invoiceService = inject(InvoiceService);
  private readonly toastr = inject(ToastrService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly searchSubject = new Subject<string>();

  readonly isLoading = signal(false);
  readonly deletingId = signal<string | null>(null);
  readonly result = signal<PaginatedList<Invoice> | null>(null);

  readonly pageNumber = signal(1);
  readonly pageSize = 10;

  readonly search = signal('');
  readonly startDate = signal<string | null>(null);
  readonly endDate = signal<string | null>(null);

  readonly invoices = computed(() => this.result()?.items ?? []);
  readonly totalCount = computed(() => this.result()?.totalCount ?? 0);
  readonly totalPages = computed(() => this.result()?.totalPages ?? 0);
  readonly hasNext = computed(() => this.result()?.hasNextPage ?? false);
  readonly hasPrev = computed(() => this.result()?.hasPreviousPage ?? false);

  readonly hasActiveFilters = computed(() => !!this.search() || !!this.startDate() || !!this.endDate());

  readonly columns: TableColumn[] = [
    { key: 'invoiceNumber', label: 'Fatura No' },
    { key: 'customerTitle', label: 'Müşteri' },
    { key: 'invoiceDate', label: 'Tarih' },
    { key: 'totalAmount', label: 'Toplam Tutar', align: 'end' },
    { key: 'createdAt', label: 'Kayıt Bilgisi' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  constructor() {
    this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(value => {
      this.pageNumber.set(1);
      this.search.set(value);
    });

    effect(() => this.load(this.pageNumber(), this.search(), this.startDate(), this.endDate()));
  }

  private load(page: number, text: string, start: string | null, end: string | null): void {
    this.isLoading.set(true);

    this.invoiceService
      .getAll({
        pageNumber: page,
        pageSize: this.pageSize,
        searchText: text || undefined,
        fromDate: start || undefined,
        toDate: end || undefined
      })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: data => this.result.set(data),
        error: () => this.toastr.error('Veriler yüklenirken bir hata oluştu.')
      });
  }

  onInputChange(value: string): void {
    this.searchSubject.next(value);
  }

  onStartDateChange(value: string): void {
    this.pageNumber.set(1);
    this.startDate.set(value || null);
  }

  onEndDateChange(value: string): void {
    this.pageNumber.set(1);
    this.endDate.set(value || null);
  }

  clearFilters(searchInput: HTMLInputElement): void {
    searchInput.value = '';
    this.pageNumber.set(1);
    this.search.set('');
    this.startDate.set(null);
    this.endDate.set(null);
  }

  goToPage(p: number): void {
    this.pageNumber.set(p);
  }

  async onDelete(invoice: Invoice): Promise<void> {
    if (!this.auth.hasPermission('invoices.delete')) {
      this.toastr.warning('Fatura silme yetkiniz bulunmuyor.', 'Yetki Engeli');
      return;
    }

    const res = await Swal.fire({
      title: 'Faturayı Sil?',
      text: `${invoice.invoiceNumber} nolu fatura kalıcı olarak silinecek.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false,
    });

    if (!res.isConfirmed) return;

    this.deletingId.set(invoice.id);
    this.invoiceService.delete(invoice.id).subscribe({
      next: () => {
        this.toastr.success('Fatura başarıyla silindi.');
        this.load(this.pageNumber(), this.search(), this.startDate(), this.endDate());
        this.deletingId.set(null);
      },
      error: () => this.deletingId.set(null)
    });
  }
  printInvoice(id: string): void {
    window.open(`/invoices/${id}/view`, '_blank', 'noopener,noreferrer');
  }
}