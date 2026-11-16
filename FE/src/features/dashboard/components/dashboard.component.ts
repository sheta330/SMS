import { Component, inject } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [TranslatePipe],
  template: `
    <div class="min-h-screen bg-gray-50">
      <main class="max-w-7xl mx-auto px-4 ps-4 pe-4 py-6">
        <div class="bg-white rounded-lg shadow-md p-6">
          <h1 class="text-2xl font-bold text-gray-900 mb-4">{{ 'app.title' | translate }}</h1>
          <p class="text-gray-600">
            {{ 'common.welcome' | translate }} {{ authStore.user()?.fullName || '' }}
          </p>
        </div>
      </main>
    </div>
  `,
})
export class DashboardComponent {
  readonly authStore = inject(AuthStore);
  private readonly locale = inject(LocaleService);

  langLabel(): string {
    return this.locale.currentLang() === 'ar' ? 'en' : 'ar';
  }

  toggleLang(): void {
    this.locale.setLanguage(this.locale.currentLang() === 'ar' ? 'en' : 'ar');
  }

  logout(): void {
    this.authStore.logout();
  }
}