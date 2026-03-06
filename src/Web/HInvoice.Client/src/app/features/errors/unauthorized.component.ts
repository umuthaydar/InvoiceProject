import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  template: `
    <div class="d-flex align-items-center justify-content-center min-vh-100 bg-light px-3">

      <div class="card border-0 shadow-lg rounded-4 p-5 text-center" style="max-width: 480px;">

        <div class="mb-4 text-danger">
          <i class="bi bi-shield-lock-fill display-1"></i>
        </div>

        <h3 class="fw-bold mb-2">Erişim Reddedildi</h3>

        <p class="text-muted mb-4">
          Bu sayfaya erişim yetkiniz bulunmamaktadır.
        </p>

        <div class="d-grid gap-2">
          <button
            class="btn btn-primary rounded-3"
            (click)="goHome()"
          >
            <i class="bi bi-house-door me-2"></i>
            Ana Sayfaya Dön
          </button>

          <button
            class="btn btn-outline-secondary rounded-3"
            [disabled]="isLoggingOut()"
            (click)="logout()"
          >
            <i class="bi bi-box-arrow-right me-2"></i>
            Çıkış Yap
          </button>
        </div>

      </div>

    </div>
  `,
})
export class UnauthorizedComponent {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  readonly isLoggingOut = signal(false);

  goHome(): void {
    this.router.navigate(['/dashboard']);
  }

  logout(): void {
    if (this.isLoggingOut()) return;

    this.isLoggingOut.set(true);

    this.authService.logout();

    this.router.navigate(['/auth/login']);
  }
}