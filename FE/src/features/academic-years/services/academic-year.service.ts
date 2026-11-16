import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom, map, Observable } from 'rxjs';
import {
  injectQuery,
  injectMutation,
} from '@tanstack/angular-query-experimental';

import { environment } from '../../../environments/environment';
import {
  AcademicYear,
  AcademicYearDto,
  CreateAcademicYearRequest,
  PaginatedResponse,
  UpdateAcademicYearRequest,
  mapAcademicYearFromApi,
  mapCreateAcademicYearToApi,
  mapUpdateAcademicYearToApi,
} from '../types/academic-year.types';

export interface AcademicYearsQueryParams {
  page?: number;
  pageSize?: number;
  sort?: string;
  sortDir?: 'asc' | 'desc';
  search?: string;
}

@Injectable({ providedIn: 'root' })
export class AcademicYearService {
  readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/academic-years`;

  /**
   * Fetch paginated academic years via TanStack Query.
   */
  useAcademicYears(params: AcademicYearsQueryParams = {}) {
    return injectQuery(() => ({
      queryKey: ['academic-years', params],
      queryFn: async () => {
        let httpParams = new HttpParams();
        if (params.page) httpParams = httpParams.set('page', String(params.page));
        if (params.pageSize)
          httpParams = httpParams.set('pageSize', String(params.pageSize));
        if (params.sort) httpParams = httpParams.set('sort', params.sort);
        if (params.sortDir)
          httpParams = httpParams.set('sortDir', params.sortDir);
        if (params.search) httpParams = httpParams.set('search', params.search);

        const response = await firstValueFrom<PaginatedResponse<AcademicYearDto>>(
          this.http.get<PaginatedResponse<AcademicYearDto>>(
            this.base,
            { params: httpParams },
          ),
        );
        return {
          items: response.data.map(mapAcademicYearFromApi),
          total: response.meta.total,
          page: response.meta.page,
          pageSize: response.meta.pageSize,
          totalPages: response.meta.totalPages,
        };
      },
    }));
  }

  /**
   * Create a new academic year.
   */
  createAcademicYear(request: CreateAcademicYearRequest): Observable<AcademicYear> {
    const payload = mapCreateAcademicYearToApi(request);
    return this.http.post<AcademicYearDto>(this.base, payload).pipe(
      map((dto) => mapAcademicYearFromApi(dto))
    );
  }

  /**
   * Update an existing academic year.
   */
  updateAcademicYear(
    id: string,
    request: UpdateAcademicYearRequest,
  ): Observable<AcademicYear> {
    const payload = mapUpdateAcademicYearToApi(request);
    return this.http.put<AcademicYearDto>(`${this.base}/${id}`, payload).pipe(
      map((dto) => mapAcademicYearFromApi(dto))
    );
  }

  /**
   * Delete an academic year.
   */
  deleteAcademicYear(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  /**
   * Create mutation hook for TanStack Query (create).
   */
  useCreateAcademicYearMutation() {
    return injectMutation(() => ({
      mutationFn: (request: CreateAcademicYearRequest) =>
        firstValueFrom(this.createAcademicYear(request)),
    }));
  }

  /**
   * Create mutation hook for TanStack Query (update).
   */
  useUpdateAcademicYearMutation() {
    return injectMutation(() => ({
      mutationFn: ({
        id,
        request,
      }: { id: string; request: UpdateAcademicYearRequest }) =>
        firstValueFrom(this.updateAcademicYear(id, request)),
    }));
  }

  /**
   * Create mutation hook for TanStack Query (delete).
   */
  useDeleteAcademicYearMutation() {
    return injectMutation(() => ({
      mutationFn: (id: string) => firstValueFrom(this.deleteAcademicYear(id)),
    }));
  }

  /**
   * Helper: format date string for display (YYYY-MM-DD).
   */
  static formatDate(dateStr: string | null | undefined): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    if (isNaN(d.getTime())) return dateStr;
    return d.toISOString().split('T')[0];
  }
}