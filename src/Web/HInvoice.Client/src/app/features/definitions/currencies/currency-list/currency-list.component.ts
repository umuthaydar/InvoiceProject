import { Component, inject, signal, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs/operators';
import { LookupService } from '../../lookup.service';
import { Currency } from '../../lookup.model';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '@hfatura/core';
import Swal from 'sweetalert2';
import { HasPermissionDirective, TableCellDirective, TableColumn, TableComponent } from '@hfatura/shared';

@Component({
  selector: 'app-currency-list',
  standalone: true,
  imports: [RouterLink, CommonModule, TableComponent, TableCellDirective, HasPermissionDirective],
  templateUrl: './currency-list.component.html',
})
export class CurrencyListComponent implements OnInit {
  private readonly lookupService = inject(LookupService);
  private readonly toastr = inject(ToastrService);
  private readonly auth = inject(AuthService);

  readonly isLoading = signal(false);
  readonly currencies = signal<Currency[]>([]);
  readonly deletingId = signal<string | null>(null);

  readonly columns: TableColumn[] = [
    { key: 'code', label: 'Kod' },
    { key: 'name', label: 'Ad' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  ngOnInit(): void { this.load(); }

  private load(): void {
    this.isLoading.set(true);
    this.lookupService.getCurrencies()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: data => this.currencies.set(data),
        error: () => {}
      });
  }

  async delete(currency: Currency): Promise<void> {
    if (!this.auth.hasPermission('lookup.delete')) {
      this.toastr.warning('Para birimi silme yetkiniz bulunmuyor.', 'Yetki Engeli');
      return;
    }

    const confirm = await Swal.fire({
      title: 'Para Birimini Sil?',
      text: `${currency.code} silinecek. Bu işlem geri alınamaz!`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false,
    });

    if (!confirm.isConfirmed) return;

    this.deletingId.set(currency.id);
    this.lookupService.deleteCurrency(currency.id).subscribe({
      next: () => {
        this.toastr.success('Para birimi başarıyla silindi.');
        this.load();
        this.deletingId.set(null);
      },
      error: () => this.deletingId.set(null)
    });
  }
}