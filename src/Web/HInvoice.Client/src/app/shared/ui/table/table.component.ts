import {
  Component,
  ContentChildren,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  QueryList,
  TemplateRef,
} from '@angular/core';
import { NgTemplateOutlet } from '@angular/common';
import { TableColumn } from './table-column.model';
import { TableCellDirective } from './table-cell.directive';

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [NgTemplateOutlet],
  templateUrl: './table.component.html',
  styles: [`
    .custom-table-header th {
      box-shadow: none !important; 
      background: linear-gradient(to bottom, #4a7ec7, #3662a6) !important;
      color: white !important;
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.8px;
      padding: 12px 15px !important;
      border: none !important;
      vertical-align: middle;
    }

    .table-hover > tbody > tr:hover {
      background-color: rgba(54, 98, 166, 0.05);
    }

    .table-responsive {
      border: 1px solid #dee2e6;
      border-radius: 8px;
      overflow: hidden;
    }

    .page-link {
      color: #3662a6;
      border-color: #dee2e6;
    }
    .page-item.disabled .page-link {
      background-color: #f8f9fa;
    }
  `]
})
export class TableComponent implements OnChanges {
  @Input() columns: TableColumn[] = [];
  @Input() rows: unknown[] = [];

  @Input() isLoading = false;
  @Input() error: string | null = null;
  @Input() emptyMessage = 'Kayıt bulunamadı.';
  @Input() emptyIcon = 'bi-inbox';

  @Input() totalPages = 0;
  @Input() totalCount: number | null = null;
  @Input() currentPage = 1;
  @Input() hasPrevPage = false;
  @Input() hasNextPage = false;
  @Input() totalLabel = 'kayıt';

  @Output() pageChange = new EventEmitter<number>();

  @ContentChildren(TableCellDirective)
  private cellTemplates!: QueryList<TableCellDirective>;

  templateMap = new Map<string, TemplateRef<{ $implicit: unknown }>>();

  ngOnChanges(): void {
    this.rebuildTemplateMap();
  }

  ngAfterContentInit(): void {
    this.rebuildTemplateMap();
    this.cellTemplates.changes.subscribe(() => this.rebuildTemplateMap());
  }

  private rebuildTemplateMap(): void {
    this.templateMap.clear();
    this.cellTemplates?.forEach((d) => this.templateMap.set(d.key, d.template));
  }

  getCellValue(row: unknown, key: string): unknown {
    return (row as Record<string, unknown>)[key] ?? '—';
  }

  headerClass(col: TableColumn): string {
    return col.align === 'end' ? 'text-end' : col.align === 'center' ? 'text-center' : '';
  }

  cellClass(col: TableColumn): string {
    const align = col.align === 'end' ? 'text-end' : col.align === 'center' ? 'text-center' : '';
    return [align, col.cellClass ?? ''].filter(Boolean).join(' ');
  }

  prev(): void {
    if (this.hasPrevPage) this.pageChange.emit(this.currentPage - 1);
  }

  next(): void {
    if (this.hasNextPage) this.pageChange.emit(this.currentPage + 1);
  }
}
