import { Injectable, signal, computed } from '@angular/core';

import {
  AuthResponse,
  InstitutionRegisterResponse,
  TenantOption,
  User,
} from '../types/auth.types';

export interface UserProfile {
  id: string;
  email: string;
  fullName: string;
  phoneNumber?: string;
  role: string | null;
  tenantId: string | null;
  tenantName: string | null;
}

@Injectable({ providedIn: 'root' })
export class AuthStore {
  readonly user = signal<User | null>(null);
  readonly userId = signal<string | null>(null);
  readonly accessToken = signal<string | null>(null);
  readonly refreshToken = signal<string | null>(null);
  readonly activeTenantId = signal<string | null>(null);
  readonly activeRole = signal<string | null>(null);
  readonly activeTenantName = signal<string | null>(null);
  readonly tenants = signal<TenantOption[] | null>(null);
  readonly selectionToken = signal<string | null>(null);
  readonly requiresTenantSelection = signal<boolean>(false);

  readonly isAuthenticated = computed(() => this.accessToken() !== null);
  readonly hasTenant = computed(() => this.activeTenantId() !== null);

  readonly profile = computed<UserProfile | null>(() => {
    const u = this.user();
    if (!u) return null;
    return {
      id: u.id,
      email: u.email,
      fullName: u.fullName,
      phoneNumber: undefined,
      role: this.activeRole(),
      tenantId: this.activeTenantId(),
      tenantName: this.activeTenantName(),
    };
  });

  setLoginResult(result: AuthResponse | { requiresTenantSelection: true; tenants: TenantOption[]; selectionToken: string }): void {
    if ('requiresTenantSelection' in result && result.requiresTenantSelection) {
      this.tenants.set(result.tenants);
      this.selectionToken.set(result.selectionToken);
      this.requiresTenantSelection.set(true);
      return;
    }
    const auth = result as AuthResponse;
    this.accessToken.set(auth.accessToken);
    this.refreshToken.set(auth.refreshToken);
    this.userId.set(auth.userId);
    this.activeTenantId.set(auth.tenantId);
    this.activeRole.set(auth.role);
    this.activeTenantName.set(null);
    this.tenants.set(null);
    this.selectionToken.set(null);
    this.requiresTenantSelection.set(false);
    if (auth.tenantId) {
      try {
        localStorage.setItem('activeTenantId', auth.tenantId);
      } catch {
        // ignore storage errors
      }
    }
  }

  setTenantSelection(result: AuthResponse): void {
    this.accessToken.set(result.accessToken);
    this.refreshToken.set(result.refreshToken);
    this.userId.set(result.userId);
    this.activeTenantId.set(result.tenantId);
    this.activeRole.set(result.role);
    this.activeTenantName.set(null);
    this.tenants.set(null);
    this.selectionToken.set(null);
    this.requiresTenantSelection.set(false);
    if (result.tenantId) {
      try {
        localStorage.setItem('activeTenantId', result.tenantId);
      } catch {
        // ignore
      }
    }
  }

  setInstitutionRegisterResult(result: InstitutionRegisterResponse): void {
    this.accessToken.set(result.accessToken);
    this.refreshToken.set(result.refreshToken);
    this.userId.set(result.user.id);
    this.user.set({
      id: result.user.id,
      email: result.user.email,
      fullName: result.user.fullName,
    });
    this.activeTenantId.set(result.tenant.id);
    this.activeTenantName.set(result.tenant.name);
    this.activeRole.set(result.tenant.role);
    this.tenants.set(null);
    this.selectionToken.set(null);
    this.requiresTenantSelection.set(false);
    if (result.tenant.id) {
      try {
        localStorage.setItem('activeTenantId', result.tenant.id);
      } catch {
        // ignore
      }
    }
  }

  switchTenant(result: AuthResponse, tenantName?: string): void {
    this.accessToken.set(result.accessToken);
    this.refreshToken.set(result.refreshToken);
    this.activeTenantId.set(result.tenantId);
    this.activeRole.set(result.role);
    this.activeTenantName.set(tenantName ?? null);
    if (result.tenantId) {
      try {
        localStorage.setItem('activeTenantId', result.tenantId);
      } catch {
        // ignore
      }
    }
  }

  updateTokens(accessToken: string, refreshToken: string): void {
    this.accessToken.set(accessToken);
    this.refreshToken.set(refreshToken);
  }

  setUserProfile(profile: { id: string; email: string; fullName: string; phoneNumber?: string }): void {
    this.user.set({
      id: profile.id,
      email: profile.email,
      fullName: profile.fullName,
    });
  }

  logout(): void {
    this.user.set(null);
    this.userId.set(null);
    this.accessToken.set(null);
    this.refreshToken.set(null);
    this.activeTenantId.set(null);
    this.activeTenantName.set(null);
    this.activeRole.set(null);
    this.tenants.set(null);
    this.selectionToken.set(null);
    this.requiresTenantSelection.set(false);
    try {
      localStorage.removeItem('activeTenantId');
    } catch {
      // ignore
    }
  }

  restoreTenantId(): string | null {
    try {
      return localStorage.getItem('activeTenantId');
    } catch {
      return null;
    }
  }
}