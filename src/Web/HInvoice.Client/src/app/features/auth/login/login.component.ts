import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { AuthService } from '@hfatura/core';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styles: [`
    .login-container { min-height: 100vh; background: #f8f9fa; }
    .auth-card { max-width: 420px; width: 100%; }
  `]
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly error = signal<string | null>(null);
  readonly showPassword = signal(false);

  readonly loginForm = this.fb.nonNullable.group({
    login: ['admin', [Validators.required]],
    password: ['Admin@123456', [Validators.required, Validators.minLength(6)]],
  });

  get f() { return this.loginForm.controls; }

  onSubmit(): void {
    if (this.loginForm.invalid || this.isSubmitting()) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.error.set(null);

    this.authService
      .login(this.loginForm.getRawValue())
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => this.router.navigate(['/dashboard'], { replaceUrl: true }),
        error: err => {
          this.error.set(err?.error?.message ?? 'Giriş yapılamadı. Bilgilerinizi kontrol edin.');
        },
      });
  }

  togglePassword(): void {
    this.showPassword.update(v => !v);
  }
}
