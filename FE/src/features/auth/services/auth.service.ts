import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  AuthResponse,
  InstitutionRegisterRequest,
  InstitutionRegisterResponse,
  LoginResponse,
  SelfRegisterRequest,
  SelectTenantRequest,
  SwitchTenantRequest,
} from '../../../types/auth.types';

export interface InstitutionRegisterRequestPayload {
  InstitutionName: string;
  Slug: string;
  AdminEmail: string;
  AdminPassword: string;
  AdminFullName: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.base}/auth/login`, { email, password });
  }

  selectTenant(selectionToken: string, tenantId: string): Observable<{ data: AuthResponse }> {
    const body: SelectTenantRequest = { selectionToken, tenantId };
    return this.http.post<{ data: AuthResponse }>(`${this.base}/auth/select-tenant`, body);
  }

  switchTenant(tenantId: string): Observable<{ data: AuthResponse }> {
    const body: SwitchTenantRequest = { tenantId };
    return this.http.post<{ data: AuthResponse }>(`${this.base}/auth/switch-tenant`, body);
  }

  refresh(refreshToken: string): Observable<{ data: AuthResponse }> {
    return this.http.post<{ data: AuthResponse }>(`${this.base}/auth/refresh`, { refreshToken });
  }

  selfRegister(request: SelfRegisterRequest): Observable<{ data: { userId: string } }> {
    return this.http.post<{ data: { userId: string } }>(`${this.base}/auth/register`, request);
  }

  registerInstitution(request: InstitutionRegisterRequestPayload): Observable<{ data: InstitutionRegisterResponse }> {
    return this.http.post<{ data: InstitutionRegisterResponse }>(
      `${this.base}/auth/register-institution`,
      request,
    );
  }
}