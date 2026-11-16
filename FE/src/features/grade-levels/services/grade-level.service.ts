import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { firstValueFrom, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  CreateGradeLevelRequest,
  GradeLevel,
  UpdateGradeLevelRequest,
  mapGradeLevelFromApi,
} from '../types/grade-level.types';

@Injectable({ providedIn: 'root' })
export class GradeLevelService {
  readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/grade-levels`;

  listGradeLevels(gradeStageId?: string): Observable<GradeLevel[]> {
    let url = `${this.base}`;
    if (gradeStageId) {
      url += `?gradeStageId=${gradeStageId}`;
    }
    return this.http.get<{ data: GradeLevel[]; meta: unknown }>(url).pipe(
      map((response) => response.data ?? []),
    );
  }

  getGradeLevel(id: string): Observable<GradeLevel> {
    return this.http.get<GradeLevel>(`${this.base}/${id}`).pipe(
      map((level) => mapGradeLevelFromApi(level)),
    );
  }

  createGradeLevel(request: CreateGradeLevelRequest): Observable<GradeLevel> {
    return this.http.post<GradeLevel>(`${this.base}`, request).pipe(
      map((level) => mapGradeLevelFromApi(level)),
    );
  }

  updateGradeLevel(id: string, request: UpdateGradeLevelRequest): Observable<GradeLevel> {
    return this.http.put<GradeLevel>(`${this.base}/${id}`, request).pipe(
      map((level) => mapGradeLevelFromApi(level)),
    );
  }

  deleteGradeLevel(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
