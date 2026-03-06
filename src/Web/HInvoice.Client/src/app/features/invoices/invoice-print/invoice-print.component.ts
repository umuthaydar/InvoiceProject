import { Component, OnInit, inject, signal, computed, ViewChild, ElementRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { InvoiceService } from '../invoice.service';
import { InvoiceDetail } from '../invoice.model';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';

@Component({
  selector: 'app-invoice-print',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './invoice-print.component.html',
  styleUrl: './invoice-print.component.scss',
})
export class InvoicePrintComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly invoiceService = inject(InvoiceService);

  @ViewChild('invoiceContent') invoiceContent!: ElementRef;

  readonly isLoading = signal(true);
  readonly invoice = signal<InvoiceDetail | null>(null);
  readonly VAT_RATE = 20;

  readonly subtotal = computed(() => {
    return this.invoice()?.invoiceLines.reduce((acc, l) => acc + (l.quantity * l.unitPrice), 0) ?? 0;
  });

  readonly currencyCode = computed(() => this.invoice()?.invoiceLines?.[0]?.currencyCode || '₺');
  readonly vat = computed(() => this.subtotal() * (this.VAT_RATE / 100));
  readonly grandTotal = computed(() => this.subtotal() + this.vat());

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) this.loadInvoice(id);
  }

  loadInvoice(id: string): void {
    this.isLoading.set(true);
    this.invoiceService.getById(id).subscribe({
      next: (data) => {
        this.invoice.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  async downloadPDF() {
    const DATA = this.invoiceContent.nativeElement;
    this.isLoading.set(true);

    try {
      const canvas = await html2canvas(DATA, {
        scale: 2,
        useCORS: true,
        backgroundColor: '#ffffff',
      });

      const imgWidth = 210; 
      const imgHeight = (canvas.height * imgWidth) / canvas.width;
      const contentDataURL = canvas.toDataURL('image/png');

      const pdf = new jsPDF('p', 'mm', 'a4');
      
      let heightLeft = imgHeight;
      let position = 0;
      const pageHeight = 297;

      pdf.addImage(contentDataURL, 'PNG', 0, position, imgWidth, imgHeight);
      heightLeft -= pageHeight;

      while (heightLeft >= 0) {
        position = heightLeft - imgHeight;
        pdf.addPage();
        pdf.addImage(contentDataURL, 'PNG', 0, position, imgWidth, imgHeight);
        heightLeft -= pageHeight;
      }
      
      pdf.save(`Fatura_${this.invoice()?.invoiceNumber}.pdf`);
    } catch (err) {
      console.error("PDF Hatası:", err);
    } finally {
      this.isLoading.set(false);
    }
  }
}