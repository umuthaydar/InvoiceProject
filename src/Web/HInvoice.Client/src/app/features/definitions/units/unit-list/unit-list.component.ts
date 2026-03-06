import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs/operators';
import { LookupService } from '../../lookup.service';
import { UnitType } from '../../lookup.model';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { HasPermissionDirective, TableCellDirective, TableColumn, TableComponent } from '@hfatura/shared';
import { AuthService } from '@hfatura/core';

@Component({
  selector: 'app-unit-list',
  standalone: true,
  imports: [RouterLink, CommonModule, TableComponent, TableCellDirective, HasPermissionDirective],
  templateUrl: './unit-list.component.html',
})
export class UnitListComponent implements OnInit {
  private readonly lookupService = inject(LookupService);
  private readonly toastr = inject(ToastrService);
  private readonly auth = inject(AuthService);

  readonly isLoading = signal(false);
  readonly units = signal<UnitType[]>([]);
  readonly deletingId = signal<string | null>(null);

  readonly columns: TableColumn[] = [
    { key: 'code', label: 'Birim Kodu' },
    { key: 'name', label: 'Birim Adı' },
    { key: 'actions', label: 'İşlemler', align: 'end' },
  ];

  ngOnInit(): void { this.load(); }

  load(): void {
    this.isLoading.set(true);
    this.lookupService.getUnitTypes()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: data => this.units.set(data)
      });
  }

  async onDelete(unit: UnitType): Promise<void> {
    if (!this.auth.hasPermission('lookup.delete')) {
      this.toastr.warning('Ölçü birimi silme yetkiniz bulunmuyor.');
      return;
    }

    const confirm = await Swal.fire({
      title: 'Birimi Sil?',
      text: `${unit.name} silinecek. Bu birimi kullanan ürünler etkilenebilir!`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet, Sil',
      cancelButtonText: 'Vazgeç',
      customClass: { confirmButton: 'btn btn-danger px-4', cancelButton: 'btn btn-light border px-4' },
      buttonsStyling: false,
      heightAuto: false
    });

    if (!confirm.isConfirmed) return;

    this.deletingId.set(unit.id);
    this.lookupService.deleteUnitType(unit.id).subscribe({
      next: () => {
        this.toastr.success('Ölçü birimi başarıyla silindi.');
        this.load();
        this.deletingId.set(null);
      },
      error: () => this.deletingId.set(null)
    });
  }
}
