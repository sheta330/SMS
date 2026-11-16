export interface ClassSection {
  id: string;
  tenantId: string;
  gradeLevelId: string;
  gradeLevelNameAr: string;
  gradeLevelNameEn: string;
  academicYearId: string;
  academicYearName: string;
  name: string;
  capacity: number;
  isActive: boolean;
}

export interface CreateClassSectionRequest {
  gradeLevelId: string;
  academicYearId: string;
  name: string;
  capacity: number;
  isActive: boolean;
}

export interface UpdateClassSectionRequest {
  name: string;
  capacity: number;
  isActive: boolean;
}

/**
 * Maps BE ClassSectionDto -> FE ClassSection view model.
 * BE envelope: { data: [...], meta } ; ClassSectionDto JSON: { id, tenantId, gradeLevelId, gradeLevelNameAr, gradeLevelNameEn, academicYearId, academicYearName, name, capacity, isActive }
 */
export function mapClassSectionFromApi(api: ClassSection): ClassSection {
  return { ...api };
}

/**
 * Maps FE CreateClassSectionRequest -> BE payload (camelCase binds to PascalCase C# DTOs).
 */
export function mapCreateClassSectionToApi(
  request: CreateClassSectionRequest,
): CreateClassSectionRequest {
  return { ...request };
}

/**
 * Maps FE UpdateClassSectionRequest -> BE payload.
 */
export function mapUpdateClassSectionToApi(
  request: UpdateClassSectionRequest,
): UpdateClassSectionRequest {
  return { ...request };
}
