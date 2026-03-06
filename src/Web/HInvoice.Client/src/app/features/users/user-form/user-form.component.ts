import { Component, EventEmitter, Output, Input, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { UserService } from '../user.service';
import { RoleService } from '../../roles/role.service';
import { UserListItem } from '../user.model';
import { Role } from '../../roles/role.model';
import { finalize } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './user-form.component.html',
})
export class UserFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly userService = inject(UserService);
  private readonly roleService = inject(RoleService);
  private readonly toastr = inject(ToastrService);

  @Input() editUser: UserListItem | null = null;
  @Output() saved = new EventEmitter<UserListItem>();
  @Output() canceled = new EventEmitter<void>();

  readonly isSaving = signal(false);
  readonly isLoadingRoles = signal(false);
  readonly roles = signal<Role[]>([]);

  readonly form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.maxLength(50)]],
    userName: ['', [Validators.required, Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    roleId: ['', [Validators.required]]
  });

  ngOnInit(): void {
    this.loadRoles();

    if (this.editUser) {
      this.form.get('password')?.clearValidators();
      this.form.get('password')?.updateValueAndValidity();

      this.form.patchValue({
        firstName: this.editUser.firstName,
        lastName: this.editUser.lastName,
        userName: this.editUser.userName,
        email: this.editUser.email,
        roleId: this.editUser.roleId,
        password: ''
      });
    }
  }

  private loadRoles(): void {
    this.isLoadingRoles.set(true);
    this.roleService.getAll({ pageSize: 100 })
      .pipe(finalize(() => this.isLoadingRoles.set(false)))
      .subscribe({
        next: (data) => this.roles.set(data.items),
        error: () => {
          this.toastr.error('Yetki rolleri listesi alınamadı.', 'Sistem Hatası');
        }
      });
  }

  onCancel(): void { this.canceled.emit(); }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toastr.warning('Lütfen zorunlu alanları eksiksiz doldurun.', 'Form Geçersiz');
      return;
    }

    this.isSaving.set(true);
    const payload = this.form.getRawValue();

    if (this.editUser) {
      const { password, ...updatePayload } = payload;
      this.userService.updateProfile(this.editUser.userId, updatePayload).subscribe({
        next: () => {
          this.isSaving.set(false);
          this.toastr.success(`${updatePayload.firstName} ${updatePayload.lastName} başarıyla güncellendi.`, 'İşlem Başarılı');

          const updatedUser: UserListItem = {
            ...this.editUser!,
            ...updatePayload,
            fullName: `${updatePayload.firstName} ${updatePayload.lastName}`
          };
          this.saved.emit(updatedUser);
        },
        error: () => {
          this.isSaving.set(false);
        },
      });
    } else {
      this.userService.register(payload).subscribe({
        next: (registeredUser) => {
          this.isSaving.set(false);
          this.toastr.success('Yeni kullanıcı sisteme tanımlandı.', 'Kayıt Başarılı');
          this.saved.emit(registeredUser);
        },
        error: () => {
          this.isSaving.set(false);
        },
      });
    }
  }
}