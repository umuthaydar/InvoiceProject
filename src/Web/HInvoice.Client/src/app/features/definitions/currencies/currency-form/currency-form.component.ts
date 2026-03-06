import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';
import { LookupService } from '../../lookup.service';

@Component({
  selector: 'app-currency-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './currency-form.component.html',
})
export class CurrencyFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly lookupService = inject(LookupService);
  private readonly toastr = inject(ToastrService);

  readonly isSaving = signal(false);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(10), Validators.pattern('^[a-zA-Z]{2,10}$')]],
    name: ['', [Validators.required, Validators.maxLength(100)]],
  });

  get f() { return this.form.controls; }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);

    const val = this.form.getRawValue();
    val.code = val.code.toUpperCase();

    this.lookupService.createCurrency(val)
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: () => {
          this.toastr.success('Para birimi sisteme tanımlandı.', 'Başarılı');
          this.router.navigate(['/definitions/currencies']);
        },
        error: () => {
         
        },
      });
  }
}
