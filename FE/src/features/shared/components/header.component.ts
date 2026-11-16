import { Component, inject, signal, computed } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, TranslatePipe],
  templateUrl: './header.component.html',
})
export class HeaderComponent {
  private readonly authStore = inject(AuthStore);
  private readonly locale = inject(LocaleService);
  private readonly router = inject(Router);

  readonly userMenuOpen = signal<boolean>(false);

  readonly fullName = computed(() => this.authStore.user()?.fullName ?? '');
  readonly email = computed(() => this.authStore.user()?.email ?? '');
  readonly tenantName = this.authStore.activeTenantName;
  readonly role = this.authStore.activeRole;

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

  toggleUserMenu(): void {
    this.userMenuOpen.set(!this.userMenuOpen());
  }

  goToProfile(): void {
    this.userMenuOpen.set(false);
    void this.router.navigate(['/profile']);
  }

  logout(): void {
    this.userMenuOpen.set(false);
    this.authStore.logout();
    void this.router.navigate(['/login']);
  }
}