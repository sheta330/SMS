export enum GradeStageType {
  Primary = 1,
  Preparatory = 2,
  Secondary = 3,
}

export interface GradeStage {
  id: string;
  nameAr: string;
  nameEn: string;
  stageCode: string;
  stageType: GradeStageType;
  order: number;
}

export interface CreateGradeStageRequest {
  nameAr: string;
  nameEn: string;
  stageCode: string;
  stage: GradeStageType;
  order: number;
}

export interface UpdateGradeStageRequest {
  nameAr?: string;
  nameEn?: string;
  stageCode?: string;
  stage?: GradeStageType;
  order?: number;
}

/**
 * Maps BE GradeStageDto -> FE GradeStage view model.
 * BE envelope: { data: [...], meta } ; GradeStageDto JSON: { id, nameAr, nameEn, stageCode, stage, order }
 */
export function mapGradeStageFromApi(api: GradeStage): GradeStage {
  return {
    id: api.id,
    nameAr: api.nameAr,
    nameEn: api.nameEn,
    stageCode: api.stageCode,
    stageType: api.stageType,
    order: api.order,
  };
}

/**
 * Maps FE CreateGradeStageRequest -> BE payload (camelCase binds to PascalCase C# DTOs).
 */
export function mapCreateGradeStageToApi(
  request: CreateGradeStageRequest,
): CreateGradeStageRequest {
  return { ...request };
}

/**
 * Maps FE UpdateGradeStageRequest -> BE payload (partial).
 */
export function mapUpdateGradeStageToApi(
  request: UpdateGradeStageRequest,
): UpdateGradeStageRequest {
  const result: UpdateGradeStageRequest = {};
  if (request.nameAr !== undefined) result.nameAr = request.nameAr;
  if (request.nameEn !== undefined) result.nameEn = request.nameEn;
  if (request.stageCode !== undefined) result.stageCode = request.stageCode;
  if (request.stage !== undefined) result.stage = request.stage;
  if (request.order !== undefined) result.order = request.order;
  return result;
}
