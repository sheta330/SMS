import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { firstValueFrom, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  CreateGradeStageRequest,
  GradeStage,
  GradeStageType,
  UpdateGradeStageRequest,
  mapGradeStageFromApi,
} from '../types/grade-stage.types';

@Injectable({ providedIn: 'root' })
export class GradeStageService {
  readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/grade-stages`;

  listGradeStages(): Observable<GradeStage[]> {
    return this.http
      .get<{ data: GradeStage[]; meta: unknown }>(`${this.base}`)
      .pipe(map((response) => response.data ?? []));
  }

  getGradeStage(id: string): Observable<GradeStage> {
    return this.http.get<GradeStage>(`${this.base}/${id}`).pipe(
      map((stage) => mapGradeStageFromApi(stage)),
    );
  }

  createGradeStage(request: CreateGradeStageRequest): Observable<GradeStage> {
    return this.http.post<GradeStage>(`${this.base}`, request).pipe(
      map((stage) => mapGradeStageFromApi(stage)),
    );
  }

  updateGradeStage(id: string, request: UpdateGradeStageRequest): Observable<GradeStage> {
    return this.http.put<GradeStage>(`${this.base}/${id}`, request).pipe(
      map((stage) => mapGradeStageFromApi(stage)),
    );
  }

  deleteGradeStage(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
