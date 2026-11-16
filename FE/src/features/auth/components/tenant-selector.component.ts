import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { injectMutation } from '@tanstack/angular-query-experimental';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthService } from '../services/auth.service';
import { AuthStore } from '../../../store/auth.store';

@Component({
  selector: 'app-tenant-selector',
  standalone: true,
  imports: [TranslatePipe],
  templateUrl: './tenant-selector.component.html',
})
export class TenantSelectorComponent {
  private readonly authService = inject(AuthService);
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);

  readonly errorMessage = signal<string | null>(null);

  readonly selectMutation = injectMutation(() => ({
    mutationFn: (tenantId: string) => {
      const token = this.authStore.selectionToken();
      if (!token) throw new Error('Missing selection token');
      return firstValueFrom(this.authService.selectTenant(token, tenantId));
    },
    onSuccess: (res) => {
      this.authStore.setTenantSelection(res.data);
      void this.router.navigate(['/dashboard']);
    },
    onError: (err: unknown) => {
      this.errorMessage.set(this.mapError(err));
    },
  }));

  select(tenantId: string): void {
    this.errorMessage.set(null);
    this.selectMutation.mutate(tenantId);
  }

  get tenants() {
    return this.authStore.tenants() ?? [];
  }

  private mapError(err: unknown): string {
    const code = (err as { error?: { error?: { code?: string } } })?.error?.error?.code;
    if (code === 'INVALID_TENANT') return 'errors.INVALID_TENANT';
    if (code === 'FORBIDDEN_TENANT') return 'errors.FORBIDDEN_TENANT';
    return 'errors.GENERIC';
  }
}