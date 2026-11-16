import { Component, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';

@Component({
  selector: 'app-profile-screen',
  standalone: true,
  imports: [TranslatePipe],
  templateUrl: './profile-screen.component.html',
})
export class ProfileScreenComponent {
  private readonly authStore = inject(AuthStore);
  private readonly locale = inject(LocaleService);
  private readonly router = inject(Router);

  readonly isLoading = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);

  readonly profile = this.authStore.profile;
  readonly fullName = computed(() => this.authStore.user()?.fullName ?? '');
  readonly email = computed(() => this.authStore.user()?.email ?? '');
  readonly role = this.authStore.activeRole;
  readonly tenantName = this.authStore.activeTenantName;
  readonly tenantId = this.authStore.activeTenantId;

  get initials(): string {
    const name = this.authStore.user()?.fullName || '';
    const parts = name.trim().split(/\s+/);
    if (parts.length >= 2) {
      return (parts[0][0] + parts[1][0]).toUpperCase();
    }
    if (parts.length === 1) {
      return parts[0][0]?.toUpperCase() || '?';
    }
    return '?';
  }

  get langLabel(): string {
    return this.locale.currentLang() === 'ar' ? 'EN' : 'AR';
  }

  toggleLang(): void {
    this.locale.setLanguage(this.locale.currentLang() === 'ar' ? 'en' : 'ar');
  }

  goBack(): void {
    void this.router.navigate(['/dashboard']);
  }
}