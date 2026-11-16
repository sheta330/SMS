# GenericSelectComponent Usage Examples

## Basic Single Select

```typescript
import { Component } from '@angular/core';
import { GenericSelectComponent } from './generic-select.component';

interface Product {
  id: number;
  name: string;
  price: number;
}

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [GenericSelectComponent],
  template: `
    <app-generic-select
      [items]="products"
      displayKey="name"
      valueKey="id"
      placeholder="Select a product..."
      (selectionChange)="onProductChange($event)"
    ></app-generic-select>
  `,
})
export class ProductFormComponent {
  products: Product[] = [
    { id: 1, name: 'Laptop', price: 999 },
    { id: 2, name: 'Mouse', price: 29 },
    { id: 3, name: 'Keyboard', price: 79 },
  ];

  selectedProduct: Product | null = null;

  onProductChange(product: Product | null): void {
    this.selectedProduct = product;
    console.log('Selected:', product);
  }
}
```

## Multi-Select with Reactive Forms

```typescript
import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { GenericSelectComponent } from './generic-select.component';

interface User {
  id: string;
  name: string;
  email: string;
}

@Component({
  selector: 'app-user-assignment',
  standalone: true,
  imports: [ReactiveFormsModule, GenericSelectComponent],
  template: `
    <form [formGroup]="form">
      <app-generic-select
        formControlName="assignedUsers"
        [items]="users"
        [multiple]="true"
        displayKey="name"
        valueKey="id"
        placeholder="Assign users..."
      ></app-generic-select>
    </form>
  `,
})
export class UserAssignmentComponent {
  private readonly fb = inject(FormBuilder);

  users: User[] = [
    { id: '1', name: 'Alice', email: 'alice@example.com' },
    { id: '2', name: 'Bob', email: 'bob@example.com' },
    { id: '3', name: 'Charlie', email: 'charlie@example.com' },
  ];

  form: FormGroup = this.fb.group({
    assignedUsers: [[]],
  });
}
```

## Using with Signals (Non-form usage)

```typescript
import { Component, signal } from '@angular/core';
import { GenericSelectComponent } from './generic-select.component';

interface Category {
  id: number;
  label: string;
}

@Component({
  selector: 'app-category-picker',
  standalone: true,
  imports: [GenericSelectComponent],
  template: `
    <app-generic-select
      [items]="categories"
      [multiple]="true"
      displayKey="label"
      valueKey="id"
      placeholder="Pick categories..."
      (selectionChange)="selected.set($event)"
    ></app-generic-select>
  `,
})
export class CategoryPickerComponent {
  categories: Category[] = [
    { id: 1, label: 'Electronics' },
    { id: 2, label: 'Clothing' },
    { id: 3, label: 'Books' },
  ];

  selected = signal<Category[]>([]);
}
```