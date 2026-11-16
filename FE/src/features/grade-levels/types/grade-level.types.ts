export interface GradeLevel {
  id: string;
  gradeStageId: string;
  gradeStageNameAr: string;
  gradeStageNameEn: string;
  nameAr: string;
  nameEn: string;
  levelNumber: number;
}

export interface CreateGradeLevelRequest {
  gradeStageId: string;
  nameAr: string;
  nameEn: string;
  levelNumber: number;
}

export interface UpdateGradeLevelRequest {
  nameAr?: string;
  nameEn?: string;
  levelNumber?: number;
}

/**
 * Maps BE GradeLevelDto -> FE GradeLevel view model.
 * BE envelope: { data: [...], meta } ; GradeLevelDto JSON: { id, gradeStageId, gradeStageNameAr, gradeStageNameEn, nameAr, nameEn, levelNumber }
 */
export function mapGradeLevelFromApi(api: GradeLevel): GradeLevel {
  return {
    id: api.id,
    gradeStageId: api.gradeStageId,
    gradeStageNameAr: api.gradeStageNameAr,
    gradeStageNameEn: api.gradeStageNameEn,
    nameAr: api.nameAr,
    nameEn: api.nameEn,
    levelNumber: api.levelNumber,
  };
}

/**
 * Maps FE CreateGradeLevelRequest -> BE payload (camelCase binds to PascalCase C# DTOs).
 */
export function mapCreateGradeLevelToApi(
  request: CreateGradeLevelRequest,
): CreateGradeLevelRequest {
  return { ...request };
}

/**
 * Maps FE UpdateGradeLevelRequest -> BE payload (partial).
 */
export function mapUpdateGradeLevelToApi(
  request: UpdateGradeLevelRequest,
): UpdateGradeLevelRequest {
  const result: UpdateGradeLevelRequest = {};
  if (request.nameAr !== undefined) result.nameAr = request.nameAr;
  if (request.nameEn !== undefined) result.nameEn = request.nameEn;
  if (request.levelNumber !== undefined) result.levelNumber = request.levelNumber;
  return result;
}
