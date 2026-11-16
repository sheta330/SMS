export interface AcademicYear {
  id: string;
  yearName: string;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface AcademicYearDto {
  id: string;
  yearName: string;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface CreateAcademicYearRequest {
  yearName: string;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface UpdateAcademicYearRequest {
  yearName?: string;
  startDate?: string;
  endDate?: string;
  isCurrent?: boolean;
}

/**
 * Maps BE AcademicYearDto (camelCase JSON) -> FE AcademicYear view model (camelCase).
 * Backend envelope: { data: T, meta: { page, pageSize, total, totalPages } }
 * Never mutate API response; map at service boundary.
 */
export function mapAcademicYearFromApi(api: AcademicYearDto): AcademicYear {
  return {
    id: api.id,
    yearName: api.yearName,
    startDate: api.startDate,
    endDate: api.endDate,
    isCurrent: api.isCurrent,
  };
}

/**
 * Maps FE CreateAcademicYearRequest (camelCase) -> BE payload (camelCase, PascalCase C# properties bind case-insensitively).
 */
export function mapCreateAcademicYearToApi(
  request: CreateAcademicYearRequest,
): CreateAcademicYearRequest {
  return {
    yearName: request.yearName,
    startDate: request.startDate,
    endDate: request.endDate,
    isCurrent: request.isCurrent,
  };
}

/**
 * Maps FE UpdateAcademicYearRequest (camelCase, partial) -> BE payload.
 */
export function mapUpdateAcademicYearToApi(
  request: UpdateAcademicYearRequest,
): UpdateAcademicYearRequest {
  const result: UpdateAcademicYearRequest = {};
  if (request.yearName !== undefined) result.yearName = request.yearName;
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
