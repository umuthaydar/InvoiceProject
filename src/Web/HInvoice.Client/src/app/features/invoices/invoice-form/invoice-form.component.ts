import { Component, OnInit, inject, signal, computed, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable, finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { ToastrService } from 'ngx-toastr';
import { InvoiceService } from '../invoice.service';
import { CustomerService } from '../../customers/customer.service';
import { Customer } from '../../customers/customer.model';
import { extractValidationErrors } from '@hfatura/core';
import { LookupService } from '../../definitions/lookup.service';
import { Currency, UnitType } from '../../definitions/lookup.model';

interface InvoiceLineValue {
  itemName: string;
  description?: string;
  quantity: number;
  unitPrice: number;
  unitTypeId: string;
}

@Component({
  selector: 'app-invoice-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './invoice-form.component.html',
})
export class InvoiceFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly invoiceService = inject(InvoiceService);
  private readonly customerService = inject(CustomerService);
  private readonly lookupService = inject(LookupService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly totalAmount = signal(0);

  readonly customers = signal<Customer[]>([]);
  readonly currencies = signal<Currency[]>([]);
  readonly unitTypes = signal<UnitType[]>([]);

  readonly currencyId = signal<string>('');

  editId: string | null = null;
  readonly isEditMode = computed(() => !!this.editId);

  readonly form = this.fb.nonNullable.group({
    invoiceNumber: ['', [Validators.required, Validators.maxLength(50)]],
    invoiceDate: [new Date().toISOString().substring(0, 10), [Validators.required]],
    customerId: ['', [Validators.required]],
    currencyId: ['', [Validators.required]],
    invoiceLines: this.fb.array<FormGroup>([]),
  });

  get f() { return this.form.controls; }
  get invoiceLines() { return this.form.controls.invoiceLines; }

  readonly selectedCurrency = computed(() => {
    const id = this.currencyId();
    return this.currencies().find(c => c.id === id);
  });
  ngOnInit(): void {
    this.loadLookups();
    this.editId = this.route.snapshot.paramMap.get('id');
    if (this.editId) this.fetchInvoice(this.editId);
    else this.addLine();

    this.form.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.calculateTotal());

    this.f.currencyId.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(val => this.currencyId.set(val ?? ''));
  }

  private loadLookups(): void {
    this.customerService.getAll({ pageSize: 1000 }).subscribe(r => this.customers.set(r.items));
    this.lookupService.getCurrencies().subscribe(d => this.currencies.set(d));
    this.lookupService.getUnitTypes().subscribe(d => this.unitTypes.set(d));
  }

  private fetchInvoice(id: string): void {
    this.isLoading.set(true);
    this.invoiceService.getById(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (inv: any) => {
          const lines = inv.invoiceLines || inv.lines || [];

          const masterCurrencyId = inv.currencyId || (lines.length > 0 ? lines[0].currencyId : '');

          this.form.patchValue({
            invoiceNumber: inv.invoiceNumber,
            invoiceDate: inv.invoiceDate.substring(0, 10),
            customerId: inv.customerId,
            currencyId: masterCurrencyId
          });

          while (this.invoiceLines.length) this.invoiceLines.removeAt(0);
          lines.forEach((l: any) => this.addLine(l));
          this.calculateTotal();
        },
        error: () => { }
      });
  }

  private newLine(data?: any) {
    return this.fb.nonNullable.group({
      itemName: [data?.itemName ?? '', Validators.required],
      description: [data?.description ?? ''],
      quantity: [data?.quantity ?? 1, [Validators.required, Validators.min(0.01)]],
      unitPrice: [data?.unitPrice ?? 0, [Validators.required, Validators.min(0)]],
      unitTypeId: [data?.unitTypeId ?? '', [Validators.required]],
    });
  }

  addLine(data?: any): void { this.invoiceLines.push(this.newLine(data)); }

  removeLine(i: number): void {
    if (this.invoiceLines.length > 1) {
      this.invoiceLines.removeAt(i);
      this.calculateTotal();
    }
  }

  private calculateTotal(): void {
    const lines = this.invoiceLines.getRawValue() as unknown as InvoiceLineValue[];
    const total = lines.reduce((sum, l) => sum + (l.quantity * l.unitPrice), 0);
    this.totalAmount.set(total);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toastr.warning('Formda eksik veya hatalı alanlar var.');
      return;
    }

    this.isSaving.set(true);
    const val = this.form.getRawValue();

    const payload: any = {
      invoiceNumber: val.invoiceNumber,
      invoiceDate: new Date(val.invoiceDate).toISOString(),
      customerId: val.customerId,
      invoiceLines: (this.invoiceLines.getRawValue() as unknown as InvoiceLineValue[]).map(l => ({
        itemName: l.itemName,
        description: l.description,
        quantity: l.quantity,
        unitPrice: l.unitPrice,
        unitTypeId: l.unitTypeId,
        currencyId: val.currencyId
      }))
    };

    const request$: Observable<any> = this.editId
      ? this.invoiceService.update(this.editId, payload)
      : this.invoiceService.create(payload);

    request$.pipe(finalize(() => this.isSaving.set(false))).subscribe({
      next: () => {
        this.toastr.success('Fatura başarıyla kaydedildi.');
        this.router.navigate(['/invoices']);
      },
      error: () => { }
    });
  }
}
