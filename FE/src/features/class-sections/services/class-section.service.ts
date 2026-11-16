import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { firstValueFrom, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  ClassSection,
  CreateClassSectionRequest,
  UpdateClassSectionRequest,
  mapClassSectionFromApi,
} from '../types/class-section.types';

@Injectable({ providedIn: 'root' })
export class ClassSectionService {
  readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/tenants`;

  private readonly endpoint = (tenantId: string) => `${this.base}/${tenantId}/class-sections`;

  listClassSections(tenantId: string, params: Record<string, string | number | boolean | undefined> = {}): Observable<ClassSection[]> {
    let query = '';
    const clean: Record<string, string> = {};
    for (const [key, value] of Object.entries(params)) {
      if (value !== undefined && value !== null && value !== '') {
        clean[key] = String(value);
      }
    }
    const qs = new URLSearchParams(clean).toString();
    const url = qs ? `${this.endpoint(tenantId)}?${qs}` : this.endpoint(tenantId);
    return this.http.get<{ data: ClassSection[]; meta: unknown }>(url).pipe(
      map((response) => response.data ?? []),
    );
  }

  getClassSection(tenantId: string, id: string): Observable<ClassSection> {
    return this.http.get<ClassSection>(`${this.endpoint(tenantId)}/${id}`).pipe(
      map((section) => mapClassSectionFromApi(section)),
    );
  }

  createClassSection(tenantId: string, request: CreateClassSectionRequest): Observable<ClassSection> {
    return this.http.post<ClassSection>(this.endpoint(tenantId), request).pipe(
      map((section) => mapClassSectionFromApi(section)),
    );
  }

  updateClassSection(tenantId: string, id: string, request: UpdateClassSectionRequest): Observable<ClassSection> {
    return this.http.put<ClassSection>(`${this.endpoint(tenantId)}/${id}`, request).pipe(
      map((section) => mapClassSectionFromApi(section)),
    );
  }

  deleteClassSection(tenantId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.endpoint(tenantId)}/${id}`);
  }
}
