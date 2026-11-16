using SMS.Application.DTOs.Academic;

namespace SMS.Application.Interfaces.Services.Academic;

public interface IAcademicFacade
{
    // Academic Years
    Task<AcademicYearDto> CreateAcademicYearAsync(CreateAcademicYearRequest request, CancellationToken ct = default);
    Task<AcademicYearDto> UpdateAcademicYearAsync(Guid id, UpdateAcademicYearRequest request, CancellationToken ct = default);
    Task<AcademicYearDto?> GetAcademicYearAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<AcademicYearDto>> ListAcademicYearsAsync(AcademicYearFilter? filter = null, CancellationToken ct = default);
    Task DeleteAcademicYearAsync(Guid id, CancellationToken ct = default);
    Task<AcademicYearDto> SetCurrentAcademicYearAsync(Guid id, CancellationToken ct = default);

    // Terms
    Task<TermDto> CreateTermAsync(CreateTermRequest request, CancellationToken ct = default);
    Task<TermDto> UpdateTermAsync(Guid id, UpdateTermRequest request, CancellationToken ct = default);
    Task<TermDto?> GetTermAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TermDto>> ListTermsAsync(TermFilter? filter = null, CancellationToken ct = default);
    Task DeleteTermAsync(Guid id, CancellationToken ct = default);

    // Grade Stages (Global)
    Task<GradeStageDto> CreateGradeStageAsync(CreateGradeStageRequest request, CancellationToken ct = default);
    Task<GradeStageDto> UpdateGradeStageAsync(Guid id, UpdateGradeStageRequest request, CancellationToken ct = default);
    Task<GradeStageDto?> GetGradeStageAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<GradeStageDto>> ListGradeStagesAsync(CancellationToken ct = default);
    Task DeleteGradeStageAsync(Guid id, CancellationToken ct = default);

    // Grade Levels (Global)
    Task<GradeLevelDto> CreateGradeLevelAsync(CreateGradeLevelRequest request, CancellationToken ct = default);
    Task<GradeLevelDto> UpdateGradeLevelAsync(Guid id, UpdateGradeLevelRequest request, CancellationToken ct = default);
    Task<GradeLevelDto?> GetGradeLevelAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<GradeLevelDto>> ListGradeLevelsAsync(GradeLevelFilter? filter = null, CancellationToken ct = default);
    Task DeleteGradeLevelAsync(Guid id, CancellationToken ct = default);

    // Class Sections (Tenant-scoped)
    Task<ClassSectionDto> CreateClassSectionAsync(Guid tenantId, CreateClassSectionRequest request, CancellationToken ct = default);
    Task<ClassSectionDto> UpdateClassSectionAsync(Guid tenantId, Guid id, UpdateClassSectionRequest request, CancellationToken ct = default);
    Task<ClassSectionDto?> GetClassSectionAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ClassSectionDto>> ListClassSectionsAsync(Guid tenantId, ClassSectionFilter? filter = null, CancellationToken ct = default);
    Task DeleteClassSectionAsync(Guid tenantId, Guid id, CancellationToken ct = default);

    // Students (Tenant-scoped)
    Task<StudentDto> CreateStudentAsync(Guid tenantId, CreateStudentRequest request, CancellationToken ct = default);
    Task<StudentDto> UpdateStudentAsync(Guid tenantId, Guid id, UpdateStudentRequest request, CancellationToken ct = default);
    Task<StudentDto?> GetStudentAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<StudentDto>> ListStudentsAsync(Guid tenantId, StudentFilter? filter = null, CancellationToken ct = default);
    Task DeleteStudentAsync(Guid tenantId, Guid id, CancellationToken ct = default);

    // Parents (Tenant-scoped)
    Task<ParentDto> CreateParentAsync(Guid tenantId, CreateParentRequest request, CancellationToken ct = default);
    Task<ParentDto> UpdateParentAsync(Guid tenantId, Guid id, UpdateParentRequest request, CancellationToken ct = default);
    Task<ParentDto?> GetParentAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ParentDto>> ListParentsAsync(Guid tenantId, ParentFilter? filter = null, CancellationToken ct = default);
    Task DeleteParentAsync(Guid tenantId, Guid id, CancellationToken ct = default);

    // Admission Applications (Tenant-scoped)
    Task<AdmissionApplicationDto> CreateAdmissionApplicationAsync(Guid tenantId, CreateAdmissionApplicationRequest request, CancellationToken ct = default);
    Task<AdmissionApplicationDto> UpdateAdmissionApplicationAsync(Guid tenantId, Guid id, UpdateAdmissionApplicationRequest request, CancellationToken ct = default);
    Task<AdmissionApplicationDto?> GetAdmissionApplicationAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<AdmissionApplicationDto>> ListAdmissionApplicationsAsync(Guid tenantId, AdmissionApplicationFilter? filter = null, CancellationToken ct = default);
    Task DeleteAdmissionApplicationAsync(Guid tenantId, Guid id, CancellationToken ct = default);

    // Parent-Student Links (Tenant-scoped)
    Task<ParentStudentLinkDto> LinkParentToStudentAsync(Guid tenantId, CreateParentStudentLinkRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ParentStudentLinkDto>> ListParentStudentLinksByParentAsync(Guid tenantId, Guid parentId, CancellationToken ct = default);
    Task<IReadOnlyList<ParentStudentLinkDto>> ListParentStudentLinksByStudentAsync(Guid tenantId, Guid studentId, CancellationToken ct = default);
    Task UnlinkParentFromStudentAsync(Guid tenantId, Guid linkId, CancellationToken ct = default);
}
