import {
  Component,
  inject,
  signal,
  input,
  output,
  computed,
} from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';

export interface DataGridColumn {
  key: string;
  labelKey: string;
  type: 'text' | 'date' | 'boolean' | 'action';
  sortable?: boolean;
  width?: string;
}

export interface DataGridConfig<T> {
  columns: DataGridColumn[];
  items: T[];
  total: number;
  page: number;
  pageSize: number;
  searchTerm: string;
  sortBy: string;
  sortDirection: 'asc' | 'desc';
  loading: boolean;
  onPageChange: (page: number) => void;
  onPageSizeChange: (pageSize: number) => void;
  onSearchChange: (search: string) => void;
  onSortChange: (sortBy: string, direction: 'asc' | 'desc') => void;
  onEdit: (item: T) => void;
  onDelete: (item: T) => void;
  editLabelKey?: string;
  deleteLabelKey?: string;
}

@Component({
  selector: 'app-data-grid',
  standalone: true,
  imports: [TranslatePipe, FormsModule],
  templateUrl: './data-grid.component.html',
})
export class DataGridComponent<T = any> {
  readonly config = input.required<DataGridConfig<T>>();

  readonly edit = output<T>();
  readonly delete = output<T>();
  readonly add = output<void>();

  readonly searchQuery = signal<string>('');
  readonly selectedPageSize = signal<number>(10);

  readonly pageInfo = computed(() => {
    const c = this.config();
    const start = (c.page - 1) * c.pageSize + 1;
    const end = Math.min(c.page * c.pageSize, c.total);
    return { start, end, total: c.total };
  });

  readonly totalPages = computed(() => {
    const c = this.config();
    return Math.ceil(c.total / c.pageSize);
  });

  readonly isSortable = (column: DataGridColumn): boolean =>
    column.sortable ?? false;

  getNextSortDirection(sortBy: string): 'asc' | 'desc' {
    const c = this.config();
    if (c.sortBy === sortBy && c.sortDirection === 'asc') {
      return 'desc';
    }
    return 'asc';
  }

  onEditItem(item: T): void {
    this.edit.emit(item);
  }

  onDeleteItem(item: T): void {
    this.delete.emit(item);
  }

  onAddItem(): void {
    this.add.emit();
  }

  trackById(_: number, item: T): any {
    return (item as any)?.id ?? _;
  }

  formatDate(dateStr: string | null | undefined): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    if (isNaN(d.getTime())) return dateStr;
    return d.toISOString().split('T')[0];
  }

  getCellValue(item: any, col: DataGridColumn): any {
    return item?.[col.key];
  }
}