import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { UserService } from '../user.service';
import { UserDetail } from '../user.model';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-user-detail',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './user-detail.component.html',
  styles: `
    .detail-card { min-height: 400px; }
    .avatar-circle-lg {
      width: 64px; height: 64px;
      display: flex; align-items: center; justify-content: center;
      border-radius: 16px; font-size: 1.5rem;
    }
  `
})
export class UserDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly userService = inject(UserService);
  private readonly toastr = inject(ToastrService);

  readonly isLoading = signal(true);
  readonly user = signal<UserDetail | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.load(id);
    } else {
      this.toastr.warning('Geçersiz kullanıcı ID.');
      this.goBack();
    }
  }

  load(id: string): void {
    this.isLoading.set(true);
    this.userService.getById(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (u) => this.user.set(u),
        error: () => this.goBack()
      });
  }

  goBack(): void { history.back(); }
}