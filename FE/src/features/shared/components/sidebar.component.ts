import { Component, inject, signal, computed, effect } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthStore } from '../../../store/auth.store';
import { LocaleService } from '../../../lib/locale.service';
import { LayoutStateService } from '../services/layout-state.service';
import { NAV_ICONS, NavGroup, NavItem } from '../config/navigation.config';
import { SMS_SEED_MENUS, toNavGroupsForRole } from '../config/seed-menus';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, TranslatePipe],
  templateUrl: './sidebar.component.html',
})
export class SidebarComponent {
  private readonly router = inject(Router);
  private readonly authStore = inject(AuthStore);
  private readonly locale = inject(LocaleService);
  private readonly layoutState = inject(LayoutStateService);

  /** Role-filtered navigation groups derived from the backend seed menu. */
  readonly groups = computed<NavGroup[]>(() =>
    toNavGroupsForRole(SMS_SEED_MENUS, this.authStore.activeRole()),
  );
  readonly isCollapsed = this.layoutState.sidebarCollapsed;
  readonly expandedGroups = signal<Set<string>>(new Set());
  readonly currentLang = this.locale.currentLang;
  readonly userFullName = computed(() => this.authStore.user()?.fullName ?? '');

  constructor() {
    // Expand the first visible navigation group by default
    effect(() => {
      const groups = this.groups();
      if (this.expandedGroups().size === 0) {
        const firstGroup = groups.find((group) => group.items.length > 0);
        if (firstGroup) {
          this.expandedGroups.set(new Set([firstGroup.labelKey]));
        }
      }
    });
  }

  get isRtl(): boolean {
    return this.currentLang() === 'ar';
  }

  isItemActive(item: NavItem): boolean {
    if (!item.route) return false;
    return this.router.isActive(item.route, item.exact ?? false);
  }

  isGroupActive(group: NavGroup): boolean {
    return group.items.some((item) => this.isItemActive(item));
  }

  isGroupExpanded(labelKey: string): boolean {
    return this.expandedGroups().has(labelKey);
  }

  toggleGroup(labelKey: string): void {
    const current = new Set(this.expandedGroups());
    if (current.has(labelKey)) {
      current.delete(labelKey);
    } else {
      current.add(labelKey);
    }
    this.expandedGroups.set(current);
  }

  toggleCollapse(): void {
    this.layoutState.toggleSidebar();
  }

  getSidebarWidth(): string {
    return this.isCollapsed() ? 'w-16' : 'w-64';
  }

  getSidebarClasses(): string {
    const base = 'fixed inset-y-0 z-40 transition-all duration-300 ease-in-out bg-white border-e border-gray-200';
    return this.isCollapsed() ? `${base} w-16` : `${base} w-64`;
  }

  getMainContentPadding(): string {
    return this.isCollapsed() ? 'ps-16' : 'ps-64';
  }

  trackByLabel(_: number, item: NavItem): string {
    return item.labelKey;
  }

  get initials(): string {
    const name = this.authStore.user()?.fullName || '';
    const parts = name.trim().split(/\s+/);
    if (parts.length >= 2) return (parts[0][0] + parts[1][0]).toUpperCase();
    if (parts.length === 1) return parts[0][0]?.toUpperCase() || '?';
    return '?';
  }

  getIcon(iconName: string): string {
    return NAV_ICONS[iconName] ?? '';
  }
}