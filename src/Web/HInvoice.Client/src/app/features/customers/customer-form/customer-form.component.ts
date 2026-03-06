import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CustomerService } from '../customer.service';
import { finalize } from 'rxjs/operators';
import { ToastrService } from 'ngx-toastr';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './customer-form.component.html',
})
export class CustomerFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly customerService = inject(CustomerService);
  private readonly toastr = inject(ToastrService);

  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  
  editId: string | null = null;
  readonly isEditMode = computed(() => !!this.editId);

  readonly form = this.fb.nonNullable.group({
    taxNumber: ['', [Validators.required, Validators.pattern('^[0-9]{10,11}$')]],
    title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(300)]],
    address: ['', [Validators.maxLength(500)]],
    email: ['', [Validators.required, Validators.email]],
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    this.editId = this.route.snapshot.paramMap.get('id');
    if (this.editId) {
      this.loadCustomer();
    }
  }

  private loadCustomer(): void {
    this.isLoading.set(true);
    this.customerService.getById(this.editId!).subscribe({
      next: (c) => {
        this.form.patchValue(c);
        this.isLoading.set(false);
      },
      error: () => this.router.navigate(['/customers'])
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving()) {
      this.form.markAllAsTouched();
      this.toastr.warning('Lütfen formu kontrol edin.', 'Form Geçersiz');
      return;
    }

    this.isSaving.set(true);
    const value = this.form.getRawValue();

    const request$: Observable<any> = this.editId
      ? this.customerService.update(this.editId, value)
      : this.customerService.create(value);

    request$
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: (res: any) => {
          this.toastr.success(`Müşteri başarıyla ${this.isEditMode() ? 'güncellendi' : 'kaydedildi'}.`);
          this.router.navigate(['/customers']);
        },
        error: () => {
        },
      });
  }
}