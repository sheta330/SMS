import { Injectable, signal } from '@angular/core';

export interface Toast {
  id: string;
  type: 'success' | 'error' | 'warning' | 'info';
  title: string;
  message?: string;
  duration?: number;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly toasts = signal<Toast[]>([]);
  private idCounter = 0;

  readonly all = this.toasts;

  show(toast: Omit<Toast, 'id'>): string {
    const id = (++this.idCounter).toString();
    const newToast: Toast = { id, duration: 5000, ...toast };
    this.toasts.update((t) => [...t, newToast]);
    return id;
  }

  success(title: string, message?: string): string {
    return this.show({ type: 'success', title, message });
  }

  error(title: string, message?: string): string {
    return this.show({ type: 'error', title, message });
  }

  warning(title: string, message?: string): string {
    return this.show({ type: 'warning', title, message });
  }

  info(title: string, message?: string): string {
    return this.show({ type: 'info', title, message });
  }

  remove(id: string): void {
    this.toasts.update((t) => t.filter((x) => x.id !== id));
  }

  clear(): void {
    this.toasts.set([]);
  }
}