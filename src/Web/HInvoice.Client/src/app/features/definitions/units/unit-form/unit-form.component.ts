import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { LookupService } from '../../lookup.service';
import { finalize } from 'rxjs';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-unit-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './unit-form.component.html',
})
export class UnitFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly lookupService = inject(LookupService);
  private readonly toastr = inject(ToastrService);

  readonly isSaving = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(20)]],
    name: ['', [Validators.required, Validators.maxLength(100)]],
  });

   get f() {
    return this.form.controls;
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving()) {
      this.form.markAllAsTouched();
      this.toastr.warning('Lütfen zorunlu alanları doldurun.');
      return;
    }

    this.isSaving.set(true);

    const val = this.form.getRawValue();
    val.code = val.code.toUpperCase();

    this.lookupService.createUnitType(val)
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: () => {
          this.toastr.success('Ölçü birimi başarıyla tanımlandı.');
          this.router.navigate(['/definitions/units']);
        },
        error: () => {
        }
      });
  }
}