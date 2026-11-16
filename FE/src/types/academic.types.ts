// ─── Academic Year ──────────────────────────────────────────────────────
export interface AcademicYear {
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
  yearName: string;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface AcademicYearFilter {
  isCurrent?: boolean;
  search?: string;
}

// ─── Term ───────────────────────────────────────────────────────────────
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
  name: string;
  termType: TermType;
  startDate: string;
  endDate: string;
  isCurrent: boolean;
}

export interface TermFilter {
  academicYearId?: string;
  termType?: TermType;
  isCurrent?: boolean;
  search?: string;
}

// ─── Grade Stage ────────────────────────────────────────────────────────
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
  nameAr: string;
  nameEn: string;
  stageCode: string;
  stage: GradeStageType;
  order: number;
}

// ─── Grade Level ────────────────────────────────────────────────────────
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
  nameAr: string;
  nameEn: string;
  levelNumber: number;
}

export interface GradeLevelFilter {
  gradeStageId?: string;
  search?: string;
}

// ─── Class Section ──────────────────────────────────────────────────────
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

export interface ClassSectionFilter {
  gradeLevelId?: string;
  academicYearId?: string;
  isActive?: boolean;
  search?: string;
}

// ─── Admission Application ───────────────────────────────────────────────
export enum Gender {
  Male = 1,
  Female = 2,
}

export enum AdmissionStatus {
  Pending = 1,
  Approved = 2,
  Rejected = 3,
  Cancelled = 4,
}

export interface AdmissionApplication {
  id: string;
  tenantId: string;
  studentFirstNameAr: string;
  studentLastNameAr: string;
  studentFirstNameEn: string;
  studentLastNameEn: string;
  studentDateOfBirth: string | null;
  studentGender: Gender | null;
  studentNationalId: string;
  gradeLevelId: string;
  gradeLevelNameAr: string;
  academicYearId: string;
  academicYearName: string;
  parentFirstNameAr: string;
  parentLastNameAr: string;
  parentPhoneNumber: string;
  parentEmail: string;
  status: AdmissionStatus;
  applicationDate: string;
  notes: string | null;
}

export interface CreateAdmissionApplicationRequest {
  studentFirstNameAr: string;
  studentLastNameAr: string;
  studentFirstNameEn: string;
  studentLastNameEn: string;
  studentDateOfBirth: string | null;
  studentGender: Gender | null;
  studentNationalId: string;
  gradeLevelId: string;
  academicYearId: string;
  parentFirstNameAr: string;
  parentLastNameAr: string;
  parentPhoneNumber: string;
  parentEmail: string;
  notes: string | null;
}

export interface UpdateAdmissionApplicationRequest {
  status: AdmissionStatus;
  notes: string | null;
}

export interface AdmissionApplicationFilter {
  status?: AdmissionStatus;
  gradeLevelId?: string;
  academicYearId?: string;
  search?: string;
}

// ─── Student ────────────────────────────────────────────────────────────
export enum StudentStatus {
  Active = 1,
  Suspended = 2,
  Transferred = 3,
  Graduated = 4,
}

export interface Student {
  id: string;
  tenantId: string;
  nationalId: string;
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  fullNameAr: string;
  fullNameEn: string;
  dateOfBirth: string | null;
  gender: Gender | null;
  classSectionId: string | null;
  classSectionName: string | null;
  academicYearId: string | null;
  academicYearName: string | null;
  status: StudentStatus;
  enrollmentDate: string;
}

export interface CreateStudentRequest {
  nationalId: string;
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  dateOfBirth: string | null;
  gender: Gender | null;
  classSectionId: string | null;
  academicYearId: string | null;
  status: StudentStatus;
  enrollmentDate: string;
}

export interface UpdateStudentRequest {
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  dateOfBirth: string | null;
  gender: Gender | null;
  classSectionId: string | null;
  academicYearId: string | null;
  status: StudentStatus;
}

export interface StudentFilter {
  classSectionId?: string;
  academicYearId?: string;
  status?: StudentStatus;
  gender?: Gender;
  search?: string;
}

// ─── Parent ─────────────────────────────────────────────────────────────
export interface Parent {
  id: string;
  tenantId: string;
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  fullNameAr: string;
  fullNameEn: string;
  email: string;
  phoneNumber: string;
  nationalId: string;
  relationship: string;
  isPrimaryContact: boolean;
}

export interface CreateParentRequest {
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  email: string;
  phoneNumber: string;
  nationalId: string;
  relationship: string;
  isPrimaryContact: boolean;
}

export interface UpdateParentRequest {
  firstNameAr: string;
  lastNameAr: string;
  firstNameEn: string;
  lastNameEn: string;
  email: string;
  phoneNumber: string;
  nationalId: string;
  relationship: string;
  isPrimaryContact: boolean;
}

export interface ParentFilter {
  search?: string;
}

// ─── Parent-Student Link ────────────────────────────────────────────────
export interface ParentStudentLink {
  id: string;
  tenantId: string;
  parentId: string;
  parentName: string;
  studentId: string;
  studentName: string;
  isPrimary: boolean;
}

export interface CreateParentStudentLinkRequest {
  parentId: string;
  studentId: string;
  isPrimary: boolean;
}

// ─── Mapper Functions ───────────────────────────────────────────────────
// These map BE DTOs (PascalCase JSON -> camelCase FE view models)

export function mapAcademicYearFromApi(api: any): AcademicYear {
  return {
    id: api.id,
    yearName: api.yearName,
    startDate: api.startDate,
    endDate: api.endDate,
    isCurrent: api.isCurrent,
  };
}

export function mapTermFromApi(api: any): Term {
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

export function mapGradeStageFromApi(api: any): GradeStage {
  return {
    id: api.id,
    nameAr: api.nameAr,
    nameEn: api.nameEn,
    stageCode: api.stageCode,
    stageType: api.stageType,
    order: api.order,
  };
}

export function mapGradeLevelFromApi(api: any): GradeLevel {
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

export function mapClassSectionFromApi(api: any): ClassSection {
  return {
    id: api.id,
    tenantId: api.tenantId,
    gradeLevelId: api.gradeLevelId,
    gradeLevelNameAr: api.gradeLevelNameAr,
    gradeLevelNameEn: api.gradeLevelNameEn,
    academicYearId: api.academicYearId,
    academicYearName: api.academicYearName,
    name: api.name,
    capacity: api.capacity,
    isActive: api.isActive,
  };
}

export function mapAdmissionApplicationFromApi(api: any): AdmissionApplication {
  return {
    id: api.id,
    tenantId: api.tenantId,
    studentFirstNameAr: api.studentFirstNameAr,
    studentLastNameAr: api.studentLastNameAr,
    studentFirstNameEn: api.studentFirstNameEn,
    studentLastNameEn: api.studentLastNameEn,
    studentDateOfBirth: api.studentDateOfBirth,
    studentGender: api.studentGender,
    studentNationalId: api.studentNationalId,
    gradeLevelId: api.gradeLevelId,
    gradeLevelNameAr: api.gradeLevelNameAr,
    academicYearId: api.academicYearId,
    academicYearName: api.academicYearName,
    parentFirstNameAr: api.parentFirstNameAr,
    parentLastNameAr: api.parentLastNameAr,
    parentPhoneNumber: api.parentPhoneNumber,
    parentEmail: api.parentEmail,
    status: api.status,
    applicationDate: api.applicationDate,
    notes: api.notes,
  };
}

export function mapStudentFromApi(api: any): Student {
  return {
    id: api.id,
    tenantId: api.tenantId,
    nationalId: api.nationalId,
    firstNameAr: api.firstNameAr,
    lastNameAr: api.lastNameAr,
    firstNameEn: api.firstNameEn,
    lastNameEn: api.lastNameEn,
    fullNameAr: api.fullNameAr,
    fullNameEn: api.fullNameEn,
    dateOfBirth: api.dateOfBirth,
    gender: api.gender,
    classSectionId: api.classSectionId,
    classSectionName: api.classSectionName,
    academicYearId: api.academicYearId,
    academicYearName: api.academicYearName,
    status: api.status,
    enrollmentDate: api.enrollmentDate,
  };
}

export function mapParentFromApi(api: any): Parent {
  return {
    id: api.id,
    tenantId: api.tenantId,
    firstNameAr: api.firstNameAr,
    lastNameAr: api.lastNameAr,
    firstNameEn: api.firstNameEn,
    lastNameEn: api.lastNameEn,
    fullNameAr: api.fullNameAr,
    fullNameEn: api.fullNameEn,
    email: api.email,
    phoneNumber: api.phoneNumber,
    nationalId: api.nationalId,
    relationship: api.relationship,
    isPrimaryContact: api.isPrimaryContact,
  };
}

export function mapParentStudentLinkFromApi(api: any): ParentStudentLink {
  return {
    id: api.id,
    tenantId: api.tenantId,
    parentId: api.parentId,
    parentName: api.parentName,
    studentId: api.studentId,
    studentName: api.studentName,
    isPrimary: api.isPrimary,
  };
}