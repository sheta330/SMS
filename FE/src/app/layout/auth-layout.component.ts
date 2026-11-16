import { Component, inject, effect } from '@angular/core';
import { RouterOutlet, Router } from '@angular/router';

import { AuthStore } from '../../store/auth.store';
import { HeaderComponent } from '../../features/shared/components/header.component';
import { SidebarComponent } from '../../features/shared/components/sidebar.component';
import { ToastContainerComponent } from '../../features/shared/components/toast-container/toast-container.component';
import { LayoutStateService } from '../../features/shared/services/layout-state.service';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent, SidebarComponent, ToastContainerComponent],
  templateUrl: './auth-layout.component.html',
})
export class AuthLayoutComponent {
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);
  readonly layoutState = inject(LayoutStateService);

  constructor() {
    effect(() => {
      if (!this.authStore.isAuthenticated()) {
        void this.router.navigate(['/login']);
      }
    });
  }

  getMainContentPadding(): string {
    return this.layoutState.sidebarCollapsed() ? 'ps-16' : 'ps-64';
  }
}