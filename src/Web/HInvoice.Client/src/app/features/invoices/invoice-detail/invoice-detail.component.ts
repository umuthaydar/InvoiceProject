import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { InvoiceService } from '../invoice.service';
import { InvoiceDetail } from '../invoice.model';
import { finalize } from 'rxjs/operators';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '@hfatura/core';
import Swal from 'sweetalert2';
import { HasPermissionDirective } from '@hfatura/shared';

@Component({
  selector: 'app-invoice-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, HasPermissionDirective],
  templateUrl: './invoice-detail.component.html',
})
export class InvoiceDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly invoiceService = inject(InvoiceService);
  private readonly toastr = inject(ToastrService);
  private readonly auth = inject(AuthService);

  readonly isLoading = signal(true);
  readonly invoice = signal<InvoiceDetail | null>(null);
  
  invoiceId = '';
  readonly VAT_RATE = 20;

  readonly subtotal = computed(() => {
    const lines = this.invoice()?.invoiceLines ?? [];
    return lines.reduce((acc, l) => acc + (l.quantity * l.unitPrice), 0);
  });
  
  readonly vat = computed(() => this.subtotal() * (this.VAT_RATE / 100));
  readonly grandTotal = computed(() => this.subtotal() + this.vat());

  ngOnInit(): void {
    this.invoiceId = this.route.snapshot.paramMap.get('id') ?? '';
    if (this.invoiceId) this.load();
    else this.router.navigate(['/invoices']);
  }

  load(): void {
    this.isLoading.set(true);
    this.invoiceService.getById(this.invoiceId)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => this.invoice.set(res),
        error: () => this.router.navigate(['/invoices']) 
      });
  }

  openPrint(): void {
    window.open(`/invoices/${this.invoiceId}/view`, '_blank', 'noopener,noreferrer');
  }

  async deleteInvoice(): Promise<void> {
    if (!this.auth.hasPermission('invoices.delete')) {
      this.toastr.warning('Bu faturayı silme yetkiniz yok.', 'Yetki Engeli');
      return;
    }

    const res = await Swal.fire({
      title: 'Faturayı Sil?',
      text: 'Bu fatura kalıcı olarak silinecek. Finansal kayıtlarınız ve raporlarınız güncellenecektir.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false
    });

    if (res.isConfirmed) {
      this.invoiceService.delete(this.invoiceId).subscribe({
        next: () => {
          this.toastr.success('Fatura başarıyla silindi.');
          this.router.navigate(['/invoices']);
        }
      });
    }
  }
}
