import {
  Component,
  forwardRef,
  inject,
  input,
  output,
  signal,
  computed,
  effect,
  HostListener,
  ElementRef,
  Renderer2,
  OnInit,
  AfterViewInit,
  OnChanges,
  SimpleChanges,
  DoCheck,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';

/**
 * Generic Select Component
 * ------------------------
 * A reusable, accessible select component supporting single and multi-selection
 * with real-time search/filtering. Implements ControlValueAccessor for
 * seamless integration with Angular Reactive Forms.
 *
 * @example
 * ```html
 * <app-generic-select
 *   [items]="users"
 *   [multiple]="true"
 *   displayKey="name"
 *   valueKey="id"
 *   placeholder="Select users..."
 *   [(ngModel)]="selectedUsers"
 *   (selectionChange)="onSelectionChange($event)"
 * ></app-generic-select>
 * ```
 */
@Component({
  selector: 'app-generic-select',
  standalone: true,
  imports: [TranslatePipe],
  templateUrl: './generic-select.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => GenericSelectComponent),
      multi: true,
    },
  ],
})
export class GenericSelectComponent<T> implements ControlValueAccessor, OnInit {
  private readonly elRef = inject(ElementRef);
  private readonly renderer = inject(Renderer2);

  // ── Inputs ──────────────────────────────────────────────────────────────
  readonly items = input<T[]>([]);
  readonly multiple = input<boolean>(false);
  readonly displayKey = input<keyof T>('name' as keyof T);
  readonly valueKey = input<keyof T>('id' as keyof T);
  readonly placeholder = input<string>('Select...');
  readonly disabled = input<boolean>(false);

  // ── Outputs ─────────────────────────────────────────────────────────────
  readonly selectionChange = output<T | T[] | null>();

  // ── Internal Signals ────────────────────────────────────────────────────
  readonly isOpen = signal<boolean>(false);
  readonly searchQuery = signal<string>('');
  readonly highlightedIndex = signal<number>(-1);

  // Internal selected state (normalized to array)
  private readonly _selectedValues = signal<T[]>([]);

  // ── Computed ────────────────────────────────────────────────────────────
  readonly filteredItems = computed(() => {
    const items = this.items();
    const query = this.searchQuery().toLowerCase().trim();
    if (!query) return items;
    return items.filter((item) => {
      const label = String(item[this.displayKey()] ?? '').toLowerCase();
      return label.includes(query);
    });
  });

  readonly selectedItems = computed(() => this._selectedValues());

  readonly selectedLabels = computed(() => {
    const displayKey = this.displayKey();
    return this._selectedValues().map((item) => String(item[displayKey] ?? ''));
  });

  readonly hasSelection = computed(() => this._selectedValues().length > 0);

  readonly triggerLabel = computed(() => {
    const selected = this._selectedValues();
    const displayKey = this.displayKey();
    if (selected.length === 0) return this.placeholder();
    if (this.multiple()) {
      if (selected.length === 1) return String(selected[0][displayKey] ?? '');
      return `${selected.length} selected`;
    }
    return String(selected[0][displayKey] ?? '');
  });

  // ── ControlValueAccessor ─────────────────────────────────────────────────
  private onChange: (value: T | T[] | null) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(value: T | T[] | null): void {
    if (value === null || value === undefined) {
      this._selectedValues.set([]);
      return;
    }
    if (this.multiple()) {
      const arr = Array.isArray(value) ? value : [value];
      this._selectedValues.set([...arr]);
    } else {
      const single = Array.isArray(value) ? (value[0] ?? null) : value;
      this._selectedValues.set(single ? [single] : []);
    }
  }

  registerOnChange(fn: (value: T | T[] | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    // Handled via input binding
  }

  // ── Lifecycle ───────────────────────────────────────────────────────────
  ngOnInit(): void {
    // Close dropdown on outside click
  }

  // ── Host Listeners ──────────────────────────────────────────────────────
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (!this.elRef.nativeElement.contains(target)) {
      this.closeDropdown();
    }
  }

  @HostListener('keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    if (!this.isOpen()) {
      if (event.key === 'Enter' || event.key === ' ' || event.key === 'ArrowDown') {
        event.preventDefault();
        this.openDropdown();
      }
      return;
    }

    const items = this.filteredItems();
    const currentIndex = this.highlightedIndex();

    switch (event.key) {
      case 'ArrowDown':
        event.preventDefault();
        this.highlightedIndex.set(Math.min(currentIndex + 1, items.length - 1));
        break;
      case 'ArrowUp':
        event.preventDefault();
        this.highlightedIndex.set(Math.max(currentIndex - 1, 0));
        break;
      case 'Enter':
        event.preventDefault();
        if (currentIndex >= 0 && currentIndex < items.length) {
          this.selectItem(items[currentIndex]);
        }
        break;
      case 'Escape':
        event.preventDefault();
        this.closeDropdown();
        break;
      case 'Home':
        event.preventDefault();
        this.highlightedIndex.set(0);
        break;
      case 'End':
        event.preventDefault();
        this.highlightedIndex.set(items.length - 1);
        break;
      case 'Backspace':
        if (!this.searchQuery() && this.multiple() && this._selectedValues().length > 0) {
          this.removeLast();
        }
        break;
    }
  }

  // ── Actions ─────────────────────────────────────────────────────────────
  toggleDropdown(): void {
    if (this.disabled()) return;
    if (this.isOpen()) {
      this.closeDropdown();
    } else {
      this.openDropdown();
    }
  }

  openDropdown(): void {
    this.isOpen.set(true);
    this.searchQuery.set('');
    this.highlightedIndex.set(0);
  }

  closeDropdown(): void {
    this.isOpen.set(false);
    this.searchQuery.set('');
    this.highlightedIndex.set(-1);
    this.onTouched();
  }

  selectItem(item: T): void {
    const valueKey = this.valueKey();
    const displayKey = this.displayKey();
    const current = [...this._selectedValues()];

    if (this.multiple()) {
      const idx = current.findIndex(
        (s) => s[valueKey] === item[valueKey],
      );
      if (idx >= 0) {
        current.splice(idx, 1);
      } else {
        current.push(item);
      }
    } else {
      current.length = 0;
      current.push(item);
      this.closeDropdown();
    }

    this._selectedValues.set(current);
    this.emitChange();
  }

  removeChip(index: number, event?: MouseEvent): void {
    event?.stopPropagation();
    const current = [...this._selectedValues()];
    current.splice(index, 1);
    this._selectedValues.set(current);
    this.emitChange();
  }

  removeLast(): void {
    const current = [...this._selectedValues()];
    current.pop();
    this._selectedValues.set(current);
    this.emitChange();
  }

  clearSearch(event: MouseEvent): void {
    event.stopPropagation();
    this.searchQuery.set('');
  }

  onSearchInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.searchQuery.set(target.value);
    this.highlightedIndex.set(0);
  }

  isSelected(item: T): boolean {
    const valueKey = this.valueKey();
    return this._selectedValues().some(
      (s) => s[valueKey] === item[valueKey],
    );
  }

  isHighlighted(index: number): boolean {
    return this.highlightedIndex() === index;
  }

  private emitChange(): void {
    const values = this._selectedValues();
    const value = this.multiple() ? values : (values.length ? values[0] : null);
    this.onChange(value);
    this.selectionChange.emit(value);
  }
}