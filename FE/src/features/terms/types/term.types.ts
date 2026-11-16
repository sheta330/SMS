export enum TermType {
  First = 1,
  Second = 2,
}

export interface Term {
  id: string;
  academicYearId: string;
  academicYearName: string;
  name: string;
  termType: TermType;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface CreateTermRequest {
  academicYearId: string;
  name: string;
  termType: TermType;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface UpdateTermRequest {
  name?: string;
  termType?: TermType;
  startDate?: string;
  endDate?: string;
  isCurrent?: boolean;
}

/**
 * Maps BE TermDto -> FE Term view model.
 * BE envelope: { data, meta } ; TermDto JSON: { id, academicYearId, academicYearName, name, termType, startDate, endDate, isCurrent }
 */
export function mapTermFromApi(api: Term): Term {
  return {
    id: api.id,
    academicYearId: api.academicYearId,
    academicYearName: api.academicYearName,
    name: api.name,
    termType: api.termType,
    startDate: api.startDate,
    endDate: api.endDate,
    isCurrent: api.isCurrent,
  };
}

/**
 * Maps FE CreateTermRequest -> BE payload (camelCase binds to PascalCase C# DTOs).
 */
export function mapCreateTermToApi(
  request: CreateTermRequest,
): CreateTermRequest {
  return { ...request };
}

/**
 * Maps FE UpdateTermRequest -> BE payload (partial).
 */
export function mapUpdateTermToApi(
  request: UpdateTermRequest,
): UpdateTermRequest {
  const result: UpdateTermRequest = {};
  if (request.name !== undefined) result.name = request.name;
  if (request.termType !== undefined) result.termType = request.termType;
  if (request.startDate !== undefined) result.startDate = request.startDate;
  if (request.endDate !== undefined) result.endDate = request.endDate;
  if (request.isCurrent !== undefined) result.isCurrent = request.isCurrent;
  return result;
}

/**
 * Paginated response wrapper matching BE envelope: { data: T[], meta: {...} }
 */
export interface PaginatedResponse<T> {
  data: T[];
  meta: {
    page: number;
    pageSize: number;
    total: number;
    totalPages: number;
  };
}
