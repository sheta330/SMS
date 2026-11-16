import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../environments/environment';
import {
  AcademicYear,
  AcademicYearFilter,
  CreateAcademicYearRequest,
  UpdateAcademicYearRequest,
  Term,
  CreateTermRequest,
  UpdateTermRequest,
  TermFilter,
  GradeStage,
  CreateGradeStageRequest,
  UpdateGradeStageRequest,
  GradeLevel,
  CreateGradeLevelRequest,
  UpdateGradeLevelRequest,
  GradeLevelFilter,
  ClassSection,
  CreateClassSectionRequest,
  UpdateClassSectionRequest,
  ClassSectionFilter,
  AdmissionApplication,
  CreateAdmissionApplicationRequest,
  UpdateAdmissionApplicationRequest,
  AdmissionApplicationFilter,
  Student,
  CreateStudentRequest,
  UpdateStudentRequest,
  StudentFilter,
  Parent,
  CreateParentRequest,
  UpdateParentRequest,
  ParentFilter,
  ParentStudentLink,
  CreateParentStudentLinkRequest,
  mapAcademicYearFromApi,
  mapTermFromApi,
  mapGradeStageFromApi,
  mapGradeLevelFromApi,
  mapClassSectionFromApi,
  mapAdmissionApplicationFromApi,
  mapStudentFromApi,
  mapParentFromApi,
  mapParentStudentLinkFromApi,
} from '../types/academic.types';

interface ApiResponse<T> {
  data: T;
}

interface PaginatedResponse<T> {
  data: T[];
  meta: { page: number; pageSize: number; total: number; totalPages: number };
}

@Injectable({ providedIn: 'root' })
export class AcademicApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  // ─── Academic Years ────────────────────────────────────────────────────
  listAcademicYears(filter?: AcademicYearFilter): Observable<ApiResponse<AcademicYear[]>> {
    let params = new HttpParams();
    if (filter?.isCurrent !== undefined) params = params.set('isCurrent', String(filter.isCurrent));
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<AcademicYear[]>>(`${this.base}/academic-years`, { params });
  }

  getAcademicYear(id: string): Observable<ApiResponse<AcademicYear>> {
    return this.http.get<ApiResponse<AcademicYear>>(`${this.base}/academic-years/${id}`);
  }

  createAcademicYear(request: CreateAcademicYearRequest): Observable<ApiResponse<AcademicYear>> {
    return this.http.post<ApiResponse<AcademicYear>>(`${this.base}/academic-years`, request);
  }

  updateAcademicYear(id: string, request: UpdateAcademicYearRequest): Observable<ApiResponse<AcademicYear>> {
    return this.http.put<ApiResponse<AcademicYear>>(`${this.base}/academic-years/${id}`, request);
  }

  deleteAcademicYear(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/academic-years/${id}`);
  }

  setCurrentAcademicYear(id: string): Observable<ApiResponse<AcademicYear>> {
    return this.http.post<ApiResponse<AcademicYear>>(`${this.base}/academic-years/${id}/set-current`, {});
  }

  // ─── Terms ──────────────────────────────────────────────────────────────
  listTerms(filter?: TermFilter): Observable<ApiResponse<Term[]>> {
    let params = new HttpParams();
    if (filter?.academicYearId) params = params.set('academicYearId', filter.academicYearId);
    if (filter?.termType) params = params.set('termType', String(filter.termType));
    if (filter?.isCurrent !== undefined) params = params.set('isCurrent', String(filter.isCurrent));
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<Term[]>>(`${this.base}/terms`, { params });
  }

  getTerm(id: string): Observable<ApiResponse<Term>> {
    return this.http.get<ApiResponse<Term>>(`${this.base}/terms/${id}`);
  }

  createTerm(request: CreateTermRequest): Observable<ApiResponse<Term>> {
    return this.http.post<ApiResponse<Term>>(`${this.base}/terms`, request);
  }

  updateTerm(id: string, request: UpdateTermRequest): Observable<ApiResponse<Term>> {
    return this.http.put<ApiResponse<Term>>(`${this.base}/terms/${id}`, request);
  }

  deleteTerm(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/terms/${id}`);
  }

  // ─── Grade Stages ────────────────────────────────────────────────────────
  listGradeStages(): Observable<ApiResponse<GradeStage[]>> {
    return this.http.get<ApiResponse<GradeStage[]>>(`${this.base}/grade-stages`);
  }

  getGradeStage(id: string): Observable<ApiResponse<GradeStage>> {
    return this.http.get<ApiResponse<GradeStage>>(`${this.base}/grade-stages/${id}`);
  }

  createGradeStage(request: CreateGradeStageRequest): Observable<ApiResponse<GradeStage>> {
    return this.http.post<ApiResponse<GradeStage>>(`${this.base}/grade-stages`, request);
  }

  updateGradeStage(id: string, request: UpdateGradeStageRequest): Observable<ApiResponse<GradeStage>> {
    return this.http.put<ApiResponse<GradeStage>>(`${this.base}/grade-stages/${id}`, request);
  }

  deleteGradeStage(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/grade-stages/${id}`);
  }

  // ─── Grade Levels ────────────────────────────────────────────────────────
  listGradeLevels(filter?: GradeLevelFilter): Observable<ApiResponse<GradeLevel[]>> {
    let params = new HttpParams();
    if (filter?.gradeStageId) params = params.set('gradeStageId', filter.gradeStageId);
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<GradeLevel[]>>(`${this.base}/grade-levels`, { params });
  }

  getGradeLevel(id: string): Observable<ApiResponse<GradeLevel>> {
    return this.http.get<ApiResponse<GradeLevel>>(`${this.base}/grade-levels/${id}`);
  }

  createGradeLevel(request: CreateGradeLevelRequest): Observable<ApiResponse<GradeLevel>> {
    return this.http.post<ApiResponse<GradeLevel>>(`${this.base}/grade-levels`, request);
  }

  updateGradeLevel(id: string, request: UpdateGradeLevelRequest): Observable<ApiResponse<GradeLevel>> {
    return this.http.put<ApiResponse<GradeLevel>>(`${this.base}/grade-levels/${id}`, request);
  }

  deleteGradeLevel(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/grade-levels/${id}`);
  }

  // ─── Class Sections ─────────────────────────────────────────────────────
  listClassSections(tenantId: string, filter?: ClassSectionFilter): Observable<ApiResponse<ClassSection[]>> {
    let params = new HttpParams();
    if (filter?.gradeLevelId) params = params.set('gradeLevelId', filter.gradeLevelId);
    if (filter?.academicYearId) params = params.set('academicYearId', filter.academicYearId);
    if (filter?.isActive !== undefined) params = params.set('isActive', String(filter.isActive));
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<ClassSection[]>>(`${this.base}/tenants/${tenantId}/class-sections`, { params });
  }

  getClassSection(tenantId: string, id: string): Observable<ApiResponse<ClassSection>> {
    return this.http.get<ApiResponse<ClassSection>>(`${this.base}/tenants/${tenantId}/class-sections/${id}`);
  }

  createClassSection(tenantId: string, request: CreateClassSectionRequest): Observable<ApiResponse<ClassSection>> {
    return this.http.post<ApiResponse<ClassSection>>(`${this.base}/tenants/${tenantId}/class-sections`, request);
  }

  updateClassSection(tenantId: string, id: string, request: UpdateClassSectionRequest): Observable<ApiResponse<ClassSection>> {
    return this.http.put<ApiResponse<ClassSection>>(`${this.base}/tenants/${tenantId}/class-sections/${id}`, request);
  }

  deleteClassSection(tenantId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tenants/${tenantId}/class-sections/${id}`);
  }

  // ─── Admission Applications ──────────────────────────────────────────────
  listAdmissionApplications(tenantId: string, filter?: AdmissionApplicationFilter): Observable<ApiResponse<AdmissionApplication[]>> {
    let params = new HttpParams();
    if (filter?.status) params = params.set('status', String(filter.status));
    if (filter?.gradeLevelId) params = params.set('gradeLevelId', filter.gradeLevelId);
    if (filter?.academicYearId) params = params.set('academicYearId', filter.academicYearId);
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<AdmissionApplication[]>>(`${this.base}/tenants/${tenantId}/admission-applications`, { params });
  }

  getAdmissionApplication(tenantId: string, id: string): Observable<ApiResponse<AdmissionApplication>> {
    return this.http.get<ApiResponse<AdmissionApplication>>(`${this.base}/tenants/${tenantId}/admission-applications/${id}`);
  }

  createAdmissionApplication(tenantId: string, request: CreateAdmissionApplicationRequest): Observable<ApiResponse<AdmissionApplication>> {
    return this.http.post<ApiResponse<AdmissionApplication>>(`${this.base}/tenants/${tenantId}/admission-applications`, request);
  }

  updateAdmissionApplication(tenantId: string, id: string, request: UpdateAdmissionApplicationRequest): Observable<ApiResponse<AdmissionApplication>> {
    return this.http.put<ApiResponse<AdmissionApplication>>(`${this.base}/tenants/${tenantId}/admission-applications/${id}`, request);
  }

  deleteAdmissionApplication(tenantId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tenants/${tenantId}/admission-applications/${id}`);
  }

  // ─── Students ───────────────────────────────────────────────────────────
  listStudents(tenantId: string, filter?: StudentFilter): Observable<ApiResponse<Student[]>> {
    let params = new HttpParams();
    if (filter?.classSectionId) params = params.set('classSectionId', filter.classSectionId);
    if (filter?.academicYearId) params = params.set('academicYearId', filter.academicYearId);
    if (filter?.status) params = params.set('status', String(filter.status));
    if (filter?.gender) params = params.set('gender', String(filter.gender));
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<Student[]>>(`${this.base}/tenants/${tenantId}/students`, { params });
  }

  getStudent(tenantId: string, id: string): Observable<ApiResponse<Student>> {
    return this.http.get<ApiResponse<Student>>(`${this.base}/tenants/${tenantId}/students/${id}`);
  }

  createStudent(tenantId: string, request: CreateStudentRequest): Observable<ApiResponse<Student>> {
    return this.http.post<ApiResponse<Student>>(`${this.base}/tenants/${tenantId}/students`, request);
  }

  updateStudent(tenantId: string, id: string, request: UpdateStudentRequest): Observable<ApiResponse<Student>> {
    return this.http.put<ApiResponse<Student>>(`${this.base}/tenants/${tenantId}/students/${id}`, request);
  }

  deleteStudent(tenantId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tenants/${tenantId}/students/${id}`);
  }

  // ─── Parents ────────────────────────────────────────────────────────────
  listParents(tenantId: string, filter?: ParentFilter): Observable<ApiResponse<Parent[]>> {
    let params = new HttpParams();
    if (filter?.search) params = params.set('search', filter.search);
    return this.http.get<ApiResponse<Parent[]>>(`${this.base}/tenants/${tenantId}/parents`, { params });
  }

  getParent(tenantId: string, id: string): Observable<ApiResponse<Parent>> {
    return this.http.get<ApiResponse<Parent>>(`${this.base}/tenants/${tenantId}/parents/${id}`);
  }

  createParent(tenantId: string, request: CreateParentRequest): Observable<ApiResponse<Parent>> {
    return this.http.post<ApiResponse<Parent>>(`${this.base}/tenants/${tenantId}/parents`, request);
  }

  updateParent(tenantId: string, id: string, request: UpdateParentRequest): Observable<ApiResponse<Parent>> {
    return this.http.put<ApiResponse<Parent>>(`${this.base}/tenants/${tenantId}/parents/${id}`, request);
  }

  deleteParent(tenantId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tenants/${tenantId}/parents/${id}`);
  }

  // ─── Parent-Student Links ──────────────────────────────────────────────
  listParentStudentLinksByParent(tenantId: string, parentId: string): Observable<ApiResponse<ParentStudentLink[]>> {
    return this.http.get<ApiResponse<ParentStudentLink[]>>(`${this.base}/tenants/${tenantId}/parent-student-links/parents/${parentId}`);
  }

  listParentStudentLinksByStudent(tenantId: string, studentId: string): Observable<ApiResponse<ParentStudentLink[]>> {
    return this.http.get<ApiResponse<ParentStudentLink[]>>(`${this.base}/tenants/${tenantId}/parent-student-links/students/${studentId}`);
  }

  linkParentToStudent(tenantId: string, request: CreateParentStudentLinkRequest): Observable<ApiResponse<ParentStudentLink>> {
    return this.http.post<ApiResponse<ParentStudentLink>>(`${this.base}/tenants/${tenantId}/parent-student-links`, request);
  }

  unlinkParentFromStudent(tenantId: string, linkId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tenants/${tenantId}/parent-student-links/${linkId}`);
  }
}