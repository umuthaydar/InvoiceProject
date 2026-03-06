import { Component, inject, signal, OnInit, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule, DecimalPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs/operators';
import { AuthService } from '@hfatura/core';
import { HasPermissionDirective } from '@hfatura/shared';

interface RevenueDetail {
  currencyCode: string;
  symbol: string;
  totalAmount: number;
}

interface DashboardStats {
  totalInvoices: number;
  totalCustomers: number;
  revenues: RevenueDetail[];
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule, 
    DecimalPipe, 
    DatePipe, 
    RouterLink, 
    HasPermissionDirective
  ],
  templateUrl: './dashboard.component.html',
  styles: `
    .stat-card { transition: all 0.2s ease; cursor: default; }
    .stat-card:hover { transform: translateY(-3px); }
    .icon-box-sm, .avatar-box-sm { width: 42px; height: 42px; display: flex; align-items: center; justify-content: center; border-radius: 12px; flex-shrink: 0; }
    .action-card { background: linear-gradient(135deg, #0d6efd 0%, #06357a 100%); position: relative; overflow: hidden; border: none; }
    .btn-white-glass { background-color: #ffffff !important; color: #0d6efd !important; border: none !important; border-radius: 10px !important; font-weight: 700 !important; box-shadow: 0 4px 15px rgba(0, 0, 0, 0.15); transition: all 0.2s ease-in-out; }
    .btn-white-glass:hover { background-color: #f1f5f9 !important; transform: scale(1.02); box-shadow: 0 6px 20px rgba(0, 0, 0, 0.2); }
    .btn-outline-white-glass { background-color: rgba(255, 255, 255, 0.1) !important; color: #ffffff !important; border: 1px solid rgba(255, 255, 255, 0.3) !important; border-radius: 10px !important; font-weight: 600 !important; backdrop-filter: blur(8px); transition: all 0.2s ease; }
    .btn-outline-white-glass:hover { background-color: rgba(255, 255, 255, 0.2) !important; border-color: rgba(255, 255, 255, 0.6) !important; transform: scale(1.02); }
    .extra-small { font-size: 0.72rem; }
    .btn-xs { padding: 0.2rem 0.6rem; font-size: 0.7rem; }
    .spin { animation: spin 1s linear infinite; }
    @keyframes spin { from { transform: rotate(0deg); } to { transform: rotate(360deg); } }
  `
})
export class DashboardComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);

  readonly isLoading = signal(false);
  readonly stats = signal<DashboardStats | null>(null);
  readonly recentInvoices = signal<any[]>([]);

  readonly user = computed(() => this.authService.user());

  ngOnInit(): void {
    this.refreshDashboard();
  }

  refreshDashboard(): void {
    this.loadStats();
    this.loadRecentInvoices();
  }

  private loadStats(): void {
    this.isLoading.set(true);
    this.http.get<DashboardStats>('dashboard/summary')
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (data) => this.stats.set(data)
      });
  }

  private loadRecentInvoices(): void {
    this.http.get<any>('invoices?pageSize=5&pageNumber=1')
      .subscribe({
        next: (res) => this.recentInvoices.set(res.items || [])
      });
  }

  getCurrencyClass(code: string): string {
    const currencyMap: Record<string, string> = {
      'TRY': 'text-primary bg-primary',
      'USD': 'text-success bg-success',
      'EUR': 'text-info bg-info',
      'GBP': 'text-warning bg-warning'
    };
    return currencyMap[code?.toUpperCase()] || 'text-secondary bg-secondary';
  }
}