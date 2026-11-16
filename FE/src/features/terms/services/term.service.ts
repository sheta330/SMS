import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { firstValueFrom, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  CreateTermRequest,
  PaginatedResponse,
  Term,
  TermType,
  UpdateTermRequest,
  mapTermFromApi,
} from '../types/term.types';

@Injectable({ providedIn: 'root' })
export class TermService {
  readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/terms`;

  listTerms(params: Record<string, string | number | undefined> = {}) {
    let httpParams = new HttpParams();
    for (const [key, value] of Object.entries(params)) {
      if (value !== undefined && value !== null && value !== '') {
        httpParams = httpParams.set(key, String(value));
      }
    }

    return this.http.get<PaginatedResponse<Term>>(`${this.base}`, { params: httpParams }).pipe(
      map((response) => ({
        items: (response.data ?? []).map(mapTermFromApi),
        total: response.meta?.total ?? (response.data?.length ?? 0),
        page: response.meta?.page ?? 1,
        pageSize: response.meta?.pageSize ?? (response.data?.length ?? 10),
        totalPages: response.meta?.totalPages ?? 1,
      })),
    );
  }

  getTerm(id: string): Observable<Term> {
    return this.http.get<Term>(`${this.base}/${id}`).pipe(
      map((term) => mapTermFromApi(term)),
    );
  }

  createTerm(request: CreateTermRequest): Observable<Term> {
    return this.http.post<Term>(`${this.base}`, request).pipe(
      map((term) => mapTermFromApi(term)),
    );
  }

  updateTerm(id: string, request: UpdateTermRequest): Observable<Term> {
    return this.http.put<Term>(`${this.base}/${id}`, request).pipe(
      map((term) => mapTermFromApi(term)),
    );
  }

  deleteTerm(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
