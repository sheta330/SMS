using FluentValidation;
using GradeStageEntity = SMS.Domain.Entities.Academic.GradeStage;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Repositories.Academic;
using SMS.Application.Interfaces.Services.Academic;
using SMS.Domain.Entities.Academic;
using SMS.Domain.Enums;
using SMS.Domain.Exceptions;

namespace SMS.Application.Facades.Academic;

public class AcademicFacade : IAcademicFacade
{
    private readonly IAcademicYearRepository _academicYearRepository;
    private readonly ITermRepository _termRepository;
    private readonly IGradeStageRepository _gradeStageRepository;
    private readonly IGradeLevelRepository _gradeLevelRepository;
    private readonly IClassSectionRepository _classSectionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IParentRepository _parentRepository;
    private readonly IAdmissionApplicationRepository _admissionApplicationRepository;
    private readonly IStudentDocumentRepository _studentDocumentRepository;
    private readonly IParentStudentLinkRepository _parentStudentLinkRepository;
    private readonly IValidator<CreateAcademicYearRequest> _academicYearValidator;
    private readonly IValidator<UpdateAcademicYearRequest> _updateAcademicYearValidator;
    private readonly IValidator<CreateTermRequest> _termValidator;
    private readonly IValidator<UpdateTermRequest> _updateTermValidator;
    private readonly IValidator<CreateGradeStageRequest> _gradeStageValidator;
    private readonly IValidator<UpdateGradeStageRequest> _updateGradeStageValidator;
    private readonly IValidator<CreateGradeLevelRequest> _gradeLevelValidator;
    private readonly IValidator<UpdateGradeLevelRequest> _updateGradeLevelValidator;
    private readonly IValidator<CreateClassSectionRequest> _classSectionValidator;
    private readonly IValidator<UpdateClassSectionRequest> _updateClassSectionValidator;
    private readonly IValidator<CreateStudentRequest> _studentValidator;
    private readonly IValidator<UpdateStudentRequest> _updateStudentValidator;
    private readonly IValidator<CreateParentRequest> _parentValidator;
    private readonly IValidator<UpdateParentRequest> _updateParentValidator;
    private readonly IValidator<CreateAdmissionApplicationRequest> _admissionValidator;
    private readonly IValidator<UpdateAdmissionApplicationRequest> _updateAdmissionValidator;

    public AcademicFacade(
        IAcademicYearRepository academicYearRepository,
        ITermRepository termRepository,
        IGradeStageRepository gradeStageRepository,
        IGradeLevelRepository gradeLevelRepository,
        IClassSectionRepository classSectionRepository,
        IStudentRepository studentRepository,
        IParentRepository parentRepository,
        IAdmissionApplicationRepository admissionApplicationRepository,
        IStudentDocumentRepository studentDocumentRepository,
        IParentStudentLinkRepository parentStudentLinkRepository,
        IValidator<CreateAcademicYearRequest> academicYearValidator,
        IValidator<UpdateAcademicYearRequest> updateAcademicYearValidator,
        IValidator<CreateTermRequest> termValidator,
        IValidator<UpdateTermRequest> updateTermValidator,
        IValidator<CreateGradeStageRequest> gradeStageValidator,
        IValidator<UpdateGradeStageRequest> updateGradeStageValidator,
        IValidator<CreateGradeLevelRequest> gradeLevelValidator,
        IValidator<UpdateGradeLevelRequest> updateGradeLevelValidator,
        IValidator<CreateClassSectionRequest> classSectionValidator,
        IValidator<UpdateClassSectionRequest> updateClassSectionValidator,
        IValidator<CreateStudentRequest> studentValidator,
        IValidator<UpdateStudentRequest> updateStudentValidator,
        IValidator<CreateParentRequest> parentValidator,
        IValidator<UpdateParentRequest> updateParentValidator,
        IValidator<CreateAdmissionApplicationRequest> admissionValidator,
        IValidator<UpdateAdmissionApplicationRequest> updateAdmissionValidator)
    {
        _academicYearRepository = academicYearRepository;
        _termRepository = termRepository;
        _gradeStageRepository = gradeStageRepository;
        _gradeLevelRepository = gradeLevelRepository;
        _classSectionRepository = classSectionRepository;
        _studentRepository = studentRepository;
        _parentRepository = parentRepository;
        _admissionApplicationRepository = admissionApplicationRepository;
        _studentDocumentRepository = studentDocumentRepository;
        _parentStudentLinkRepository = parentStudentLinkRepository;
        _academicYearValidator = academicYearValidator;
        _updateAcademicYearValidator = updateAcademicYearValidator;
        _termValidator = termValidator;
        _updateTermValidator = updateTermValidator;
        _gradeStageValidator = gradeStageValidator;
        _updateGradeStageValidator = updateGradeStageValidator;
        _gradeLevelValidator = gradeLevelValidator;
        _updateGradeLevelValidator = updateGradeLevelValidator;
        _classSectionValidator = classSectionValidator;
        _updateClassSectionValidator = updateClassSectionValidator;
        _studentValidator = studentValidator;
        _updateStudentValidator = updateStudentValidator;
        _parentValidator = parentValidator;
        _updateParentValidator = updateParentValidator;
        _admissionValidator = admissionValidator;
        _updateAdmissionValidator = updateAdmissionValidator;
    }

    // ==================== Academic Years ====================

    public async Task<AcademicYearDto> CreateAcademicYearAsync(CreateAcademicYearRequest request, CancellationToken ct = default)
    {
        await _academicYearValidator.ValidateAndThrowAsync(request, ct);

        if (request.IsCurrent)
        {
            var existingCurrent = await _academicYearRepository.IsCurrentExistsAsync(ct);
            if (existingCurrent)
                throw new BadRequestException("ACADEMIC_YEAR_CURRENT_EXISTS", "A current academic year already exists.");
        }

        var exists = await _academicYearRepository.ExistsAsync(request.YearName, ct);
        if (exists)
            throw new ConflictException("ACADEMIC_YEAR_EXISTS", "Academic year already exists.");

        var entity = new AcademicYear
        {
            YearName = request.YearName,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent
        };

        var created = await _academicYearRepository.AddAsync(entity, ct);
        return MapToDto(created);
    }

    public async Task<AcademicYearDto> UpdateAcademicYearAsync(Guid id, UpdateAcademicYearRequest request, CancellationToken ct = default)
    {
        await _updateAcademicYearValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _academicYearRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        if (request.IsCurrent)
        {
            var existingCurrent = await _academicYearRepository.IsCurrentExistsAsync(ct);
            if (existingCurrent && entity.Id != id)
                throw new BadRequestException("ACADEMIC_YEAR_CURRENT_EXISTS", "A current academic year already exists.");
        }

        entity.YearName = request.YearName;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.IsCurrent = request.IsCurrent;

        await _academicYearRepository.UpdateAsync(entity, ct);
        return MapToDto(entity);
    }

    public async Task<AcademicYearDto?> GetAcademicYearAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _academicYearRepository.GetByIdAsync(id, ct);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<AcademicYearDto>> ListAcademicYearsAsync(AcademicYearFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _academicYearRepository.ListAsync(filter, ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task DeleteAcademicYearAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _academicYearRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        await _academicYearRepository.DeleteAsync(entity, ct);
    }

    public async Task<AcademicYearDto> SetCurrentAcademicYearAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _academicYearRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        // Set all others to not current
        var all = await _academicYearRepository.ListAsync(null, ct);
        foreach (var ay in all)
        {
            ay.IsCurrent = ay.Id == id;
            await _academicYearRepository.UpdateAsync(ay, ct);
        }

        return MapToDto(entity);
    }

    // ==================== Terms ====================

    public async Task<TermDto> CreateTermAsync(CreateTermRequest request, CancellationToken ct = default)
    {
        await _termValidator.ValidateAndThrowAsync(request, ct);

        var year = await _academicYearRepository.GetByIdAsync(request.AcademicYearId, ct);
        if (year == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        if (request.IsCurrent)
        {
            var existingCurrent = await _termRepository.IsCurrentExistsForYearAsync(request.AcademicYearId, ct);
            if (existingCurrent)
                throw new BadRequestException("TERM_CURRENT_EXISTS", "A current term already exists for this academic year.");
        }

        var entity = new Term
        {
            AcademicYearId = request.AcademicYearId,
            Name = request.Name,
            TermType = request.TermType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent
        };

        var created = await _termRepository.AddAsync(entity, ct);
        return MapToDto(created, year.YearName);
    }

    public async Task<TermDto> UpdateTermAsync(Guid id, UpdateTermRequest request, CancellationToken ct = default)
    {
        await _updateTermValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _termRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("TERM_NOT_FOUND", "Term not found.");

        if (request.IsCurrent)
        {
            var existingCurrent = await _termRepository.IsCurrentExistsForYearAsync(entity.AcademicYearId, ct);
            if (existingCurrent && entity.Id != id)
                throw new BadRequestException("TERM_CURRENT_EXISTS", "A current term already exists for this academic year.");
        }

        entity.Name = request.Name;
        entity.TermType = request.TermType;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.IsCurrent = request.IsCurrent;

        await _termRepository.UpdateAsync(entity, ct);
        var year = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, year?.YearName ?? string.Empty);
    }

    public async Task<TermDto?> GetTermAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _termRepository.GetByIdAsync(id, ct);
        if (entity == null) return null;
        var year = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, year?.YearName ?? string.Empty);
    }

    public async Task<IReadOnlyList<TermDto>> ListTermsAsync(TermFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _termRepository.ListAsync(filter, ct);
        var result = new List<TermDto>();
        foreach (var entity in entities)
        {
            var year = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
            result.Add(MapToDto(entity, year?.YearName ?? string.Empty));
        }
        return result;
    }

    public async Task DeleteTermAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _termRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("TERM_NOT_FOUND", "Term not found.");

        await _termRepository.DeleteAsync(entity, ct);
    }

    // ==================== Grade Stages (Global) ====================

    public async Task<GradeStageDto> CreateGradeStageAsync(CreateGradeStageRequest request, CancellationToken ct = default)
    {
        await _gradeStageValidator.ValidateAndThrowAsync(request, ct);

        var existsByCode = await _gradeStageRepository.ExistsByCodeAsync(request.StageCode, ct);
        if (existsByCode)
            throw new ConflictException("GRADE_STAGE_CODE_EXISTS", "Stage code already exists.");

        var existsByName = await _gradeStageRepository.ExistsByNameArAsync(request.NameAr, ct);
        if (existsByName)
            throw new ConflictException("GRADE_STAGE_NAME_EXISTS", "Stage name already exists.");

        var entity = new GradeStageEntity
        {
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            StageCode = request.StageCode,
            StageType = request.Stage,
            Order = request.Order
        };

        var created = await _gradeStageRepository.AddAsync(entity, ct);
        return MapToDto(created);
    }

    public async Task<GradeStageDto> UpdateGradeStageAsync(Guid id, UpdateGradeStageRequest request, CancellationToken ct = default)
    {
        await _updateGradeStageValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _gradeStageRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("GRADE_STAGE_NOT_FOUND", "Grade stage not found.");

        var existsByCode = await _gradeStageRepository.ExistsByCodeAsync(request.StageCode, ct);
        if (existsByCode && entity.StageCode != request.StageCode)
            throw new ConflictException("GRADE_STAGE_CODE_EXISTS", "Stage code already exists.");

        var existsByName = await _gradeStageRepository.ExistsByNameArAsync(request.NameAr, ct);
        if (existsByName && entity.NameAr != request.NameAr)
            throw new ConflictException("GRADE_STAGE_NAME_EXISTS", "Stage name already exists.");

        entity.NameAr = request.NameAr;
        entity.NameEn = request.NameEn;
        entity.StageCode = request.StageCode;
        entity.StageType = request.Stage;
        entity.Order = request.Order;

        await _gradeStageRepository.UpdateAsync(entity, ct);
        return MapToDto(entity);
    }

    public async Task<GradeStageDto?> GetGradeStageAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _gradeStageRepository.GetByIdAsync(id, ct);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<GradeStageDto>> ListGradeStagesAsync(CancellationToken ct = default)
    {
        var entities = await _gradeStageRepository.ListAsync(ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task DeleteGradeStageAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _gradeStageRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("GRADE_STAGE_NOT_FOUND", "Grade stage not found.");

        await _gradeStageRepository.DeleteAsync(entity, ct);
    }

    // ==================== Grade Levels (Global) ====================

    public async Task<GradeLevelDto> CreateGradeLevelAsync(CreateGradeLevelRequest request, CancellationToken ct = default)
    {
        await _gradeLevelValidator.ValidateAndThrowAsync(request, ct);

        var stage = await _gradeStageRepository.GetByIdAsync(request.GradeStageId, ct);
        if (stage == null)
            throw new NotFoundException("GRADE_STAGE_NOT_FOUND", "Grade stage not found.");

        var exists = await _gradeLevelRepository.ExistsByLevelNumberAsync(request.GradeStageId, request.LevelNumber, ct);
        if (exists)
            throw new ConflictException("GRADE_LEVEL_EXISTS", "Grade level already exists for this stage.");

        var entity = new GradeLevel
        {
            GradeStageId = request.GradeStageId,
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            LevelNumber = request.LevelNumber
        };

        var created = await _gradeLevelRepository.AddAsync(entity, ct);
        return MapToDto(created, stage.NameAr, stage.NameEn);
    }

    public async Task<GradeLevelDto> UpdateGradeLevelAsync(Guid id, UpdateGradeLevelRequest request, CancellationToken ct = default)
    {
        await _updateGradeLevelValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _gradeLevelRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("GRADE_LEVEL_NOT_FOUND", "Grade level not found.");

        var stage = await _gradeStageRepository.GetByIdAsync(entity.GradeStageId, ct);
        var exists = await _gradeLevelRepository.ExistsByLevelNumberAsync(entity.GradeStageId, request.LevelNumber, ct);
        if (exists && entity.LevelNumber != request.LevelNumber)
            throw new ConflictException("GRADE_LEVEL_EXISTS", "Grade level already exists for this stage.");

        entity.NameAr = request.NameAr;
        entity.NameEn = request.NameEn;
        entity.LevelNumber = request.LevelNumber;

        await _gradeLevelRepository.UpdateAsync(entity, ct);
        return MapToDto(entity, stage?.NameAr ?? string.Empty, stage?.NameEn ?? string.Empty);
    }

    public async Task<GradeLevelDto?> GetGradeLevelAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _gradeLevelRepository.GetByIdAsync(id, ct);
        if (entity == null) return null;
        var stage = await _gradeStageRepository.GetByIdAsync(entity.GradeStageId, ct);
        return MapToDto(entity, stage?.NameAr ?? string.Empty, stage?.NameEn ?? string.Empty);
    }

    public async Task<IReadOnlyList<GradeLevelDto>> ListGradeLevelsAsync(GradeLevelFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _gradeLevelRepository.ListAsync(filter, ct);
        var result = new List<GradeLevelDto>();
        foreach (var entity in entities)
        {
            var stage = await _gradeStageRepository.GetByIdAsync(entity.GradeStageId, ct);
            result.Add(MapToDto(entity, stage?.NameAr ?? string.Empty, stage?.NameEn ?? string.Empty));
        }
        return result;
    }

    public async Task DeleteGradeLevelAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _gradeLevelRepository.GetByIdAsync(id, ct);
        if (entity == null)
            throw new NotFoundException("GRADE_LEVEL_NOT_FOUND", "Grade level not found.");

        await _gradeLevelRepository.DeleteAsync(entity, ct);
    }

    // ==================== Class Sections (Tenant-scoped) ====================

    public async Task<ClassSectionDto> CreateClassSectionAsync(Guid tenantId, CreateClassSectionRequest request, CancellationToken ct = default)
    {
        await _classSectionValidator.ValidateAndThrowAsync(request, ct);

        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(request.GradeLevelId, ct);
        if (gradeLevel == null)
            throw new NotFoundException("GRADE_LEVEL_NOT_FOUND", "Grade level not found.");

        var academicYear = await _academicYearRepository.GetByIdAsync(request.AcademicYearId, ct);
        if (academicYear == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        var exists = await _classSectionRepository.ExistsByNameAndYearAsync(
            tenantId, request.Name, request.GradeLevelId, request.AcademicYearId, ct);
        if (exists)
            throw new ConflictException("CLASS_SECTION_EXISTS", "Class section already exists for this grade level and academic year.");

        var entity = new ClassSection
        {
            TenantId = tenantId,
            GradeLevelId = request.GradeLevelId,
            AcademicYearId = request.AcademicYearId,
            Name = request.Name,
            Capacity = request.Capacity,
            IsActive = request.IsActive
        };

        var created = await _classSectionRepository.AddAsync(entity, ct);
        return MapToDto(created, gradeLevel.NameAr, gradeLevel.NameEn, academicYear.YearName);
    }

    public async Task<ClassSectionDto> UpdateClassSectionAsync(Guid tenantId, Guid id, UpdateClassSectionRequest request, CancellationToken ct = default)
    {
        await _updateClassSectionValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _classSectionRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("CLASS_SECTION_NOT_FOUND", "Class section not found.");

        entity.Name = request.Name;
        entity.Capacity = request.Capacity;
        entity.IsActive = request.IsActive;

        await _classSectionRepository.UpdateAsync(entity, ct);
        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
        var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, gradeLevel?.NameEn ?? string.Empty, academicYear?.YearName ?? string.Empty);
    }

    public async Task<ClassSectionDto?> GetClassSectionAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _classSectionRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null) return null;
        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
        var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, gradeLevel?.NameEn ?? string.Empty, academicYear?.YearName ?? string.Empty);
    }

    public async Task<IReadOnlyList<ClassSectionDto>> ListClassSectionsAsync(Guid tenantId, ClassSectionFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _classSectionRepository.ListAsync(tenantId, filter, ct);
        var result = new List<ClassSectionDto>();
        foreach (var entity in entities)
        {
            var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
            var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
            result.Add(MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, gradeLevel?.NameEn ?? string.Empty, academicYear?.YearName ?? string.Empty));
        }
        return result;
    }

    public async Task DeleteClassSectionAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _classSectionRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("CLASS_SECTION_NOT_FOUND", "Class section not found.");

        await _classSectionRepository.DeleteAsync(entity, ct);
    }

    // ==================== Students (Tenant-scoped) ====================

    public async Task<StudentDto> CreateStudentAsync(Guid tenantId, CreateStudentRequest request, CancellationToken ct = default)
    {
        await _studentValidator.ValidateAndThrowAsync(request, ct);

        var exists = await _studentRepository.ExistsByNationalIdAsync(request.NationalId, tenantId, ct);
        if (exists)
            throw new ConflictException("STUDENT_NATIONAL_ID_EXISTS", "Student with this national ID already exists.");

        var entity = new Student
        {
            TenantId = tenantId,
            NationalId = request.NationalId,
            FirstNameAr = request.FirstNameAr,
            LastNameAr = request.LastNameAr,
            FirstNameEn = request.FirstNameEn,
            LastNameEn = request.LastNameEn,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            ClassSectionId = request.ClassSectionId,
            AcademicYearId = request.AcademicYearId,
            Status = request.Status,
            EnrollmentDate = request.EnrollmentDate
        };

        var created = await _studentRepository.AddAsync(entity, ct);
        return MapToDto(created);
    }

    public async Task<StudentDto> UpdateStudentAsync(Guid tenantId, Guid id, UpdateStudentRequest request, CancellationToken ct = default)
    {
        await _updateStudentValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _studentRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("STUDENT_NOT_FOUND", "Student not found.");

        entity.FirstNameAr = request.FirstNameAr;
        entity.LastNameAr = request.LastNameAr;
        entity.FirstNameEn = request.FirstNameEn;
        entity.LastNameEn = request.LastNameEn;
        entity.DateOfBirth = request.DateOfBirth;
        entity.Gender = request.Gender;
        entity.ClassSectionId = request.ClassSectionId;
        entity.AcademicYearId = request.AcademicYearId;
        entity.Status = request.Status;

        await _studentRepository.UpdateAsync(entity, ct);
        return MapToDto(entity);
    }

    public async Task<StudentDto?> GetStudentAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _studentRepository.GetByIdAsync(id, tenantId, ct);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<StudentDto>> ListStudentsAsync(Guid tenantId, StudentFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _studentRepository.ListAsync(tenantId, filter, ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task DeleteStudentAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _studentRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("STUDENT_NOT_FOUND", "Student not found.");

        await _studentRepository.DeleteAsync(entity, ct);
    }

    // ==================== Parents (Tenant-scoped) ====================

    public async Task<ParentDto> CreateParentAsync(Guid tenantId, CreateParentRequest request, CancellationToken ct = default)
    {
        await _parentValidator.ValidateAndThrowAsync(request, ct);

        if (!string.IsNullOrWhiteSpace(request.NationalId))
        {
            var exists = await _parentRepository.ExistsByNationalIdAsync(request.NationalId, tenantId, ct);
            if (exists)
                throw new ConflictException("PARENT_NATIONAL_ID_EXISTS", "Parent with this national ID already exists.");
        }

        var entity = new Parent
        {
            TenantId = tenantId,
            FirstNameAr = request.FirstNameAr,
            LastNameAr = request.LastNameAr,
            FirstNameEn = request.FirstNameEn,
            LastNameEn = request.LastNameEn,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            NationalId = request.NationalId,
            Relationship = request.Relationship,
            IsPrimaryContact = request.IsPrimaryContact
        };

        var created = await _parentRepository.AddAsync(entity, ct);
        return MapToDto(created);
    }

    public async Task<ParentDto> UpdateParentAsync(Guid tenantId, Guid id, UpdateParentRequest request, CancellationToken ct = default)
    {
        await _updateParentValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _parentRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("PARENT_NOT_FOUND", "Parent not found.");

        if (!string.IsNullOrWhiteSpace(request.NationalId) && entity.NationalId != request.NationalId)
        {
            var exists = await _parentRepository.ExistsByNationalIdAsync(request.NationalId, tenantId, ct);
            if (exists)
                throw new ConflictException("PARENT_NATIONAL_ID_EXISTS", "Parent with this national ID already exists.");
        }

        entity.FirstNameAr = request.FirstNameAr;
        entity.LastNameAr = request.LastNameAr;
        entity.FirstNameEn = request.FirstNameEn;
        entity.LastNameEn = request.LastNameEn;
        entity.Email = request.Email;
        entity.PhoneNumber = request.PhoneNumber;
        entity.NationalId = request.NationalId;
        entity.Relationship = request.Relationship;
        entity.IsPrimaryContact = request.IsPrimaryContact;

        await _parentRepository.UpdateAsync(entity, ct);
        return MapToDto(entity);
    }

    public async Task<ParentDto?> GetParentAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _parentRepository.GetByIdAsync(id, tenantId, ct);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<ParentDto>> ListParentsAsync(Guid tenantId, ParentFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _parentRepository.ListAsync(tenantId, filter, ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task DeleteParentAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _parentRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("PARENT_NOT_FOUND", "Parent not found.");

        await _parentRepository.DeleteAsync(entity, ct);
    }

    // ==================== Admission Applications (Tenant-scoped) ====================

    public async Task<AdmissionApplicationDto> CreateAdmissionApplicationAsync(Guid tenantId, CreateAdmissionApplicationRequest request, CancellationToken ct = default)
    {
        await _admissionValidator.ValidateAndThrowAsync(request, ct);

        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(request.GradeLevelId, ct);
        if (gradeLevel == null)
            throw new NotFoundException("GRADE_LEVEL_NOT_FOUND", "Grade level not found.");

        var academicYear = await _academicYearRepository.GetByIdAsync(request.AcademicYearId, ct);
        if (academicYear == null)
            throw new NotFoundException("ACADEMIC_YEAR_NOT_FOUND", "Academic year not found.");

        var exists = await _admissionApplicationRepository.ExistsByStudentNationalIdAsync(request.StudentNationalId, tenantId, ct);
        if (exists)
            throw new ConflictException("ADMISSION_DUPLICATE_NATIONAL_ID", "Admission application with this student national ID already exists.");

        var entity = new AdmissionApplication
        {
            TenantId = tenantId,
            StudentFirstNameAr = request.StudentFirstNameAr,
            StudentLastNameAr = request.StudentLastNameAr,
            StudentFirstNameEn = request.StudentFirstNameEn,
            StudentLastNameEn = request.StudentLastNameEn,
            StudentDateOfBirth = request.StudentDateOfBirth,
            StudentGender = request.StudentGender,
            StudentNationalId = request.StudentNationalId,
            GradeLevelId = request.GradeLevelId,
            AcademicYearId = request.AcademicYearId,
            ParentFirstNameAr = request.ParentFirstNameAr,
            ParentLastNameAr = request.ParentLastNameAr,
            ParentPhoneNumber = request.ParentPhoneNumber,
            ParentEmail = request.ParentEmail,
            Status = AdmissionStatus.Pending,
            Notes = request.Notes
        };

        var created = await _admissionApplicationRepository.AddAsync(entity, ct);
        return MapToDto(created, gradeLevel.NameAr, academicYear.YearName);
    }

    public async Task<AdmissionApplicationDto> UpdateAdmissionApplicationAsync(Guid tenantId, Guid id, UpdateAdmissionApplicationRequest request, CancellationToken ct = default)
    {
        await _updateAdmissionValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _admissionApplicationRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("ADMISSION_APPLICATION_NOT_FOUND", "Admission application not found.");

        entity.Status = request.Status;
        entity.Notes = request.Notes;

        await _admissionApplicationRepository.UpdateAsync(entity, ct);
        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
        var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, academicYear?.YearName ?? string.Empty);
    }

    public async Task<AdmissionApplicationDto?> GetAdmissionApplicationAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _admissionApplicationRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null) return null;
        var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
        var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
        return MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, academicYear?.YearName ?? string.Empty);
    }

    public async Task<IReadOnlyList<AdmissionApplicationDto>> ListAdmissionApplicationsAsync(Guid tenantId, AdmissionApplicationFilter? filter = null, CancellationToken ct = default)
    {
        var entities = await _admissionApplicationRepository.ListAsync(tenantId, filter, ct);
        var result = new List<AdmissionApplicationDto>();
        foreach (var entity in entities)
        {
            var gradeLevel = await _gradeLevelRepository.GetByIdAsync(entity.GradeLevelId, ct);
            var academicYear = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);
            result.Add(MapToDto(entity, gradeLevel?.NameAr ?? string.Empty, academicYear?.YearName ?? string.Empty));
        }
        return result;
    }

    public async Task DeleteAdmissionApplicationAsync(Guid tenantId, Guid id, CancellationToken ct = default)
    {
        var entity = await _admissionApplicationRepository.GetByIdAsync(id, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("ADMISSION_APPLICATION_NOT_FOUND", "Admission application not found.");

        await _admissionApplicationRepository.DeleteAsync(entity, ct);
    }

    // ==================== Parent-Student Links (Tenant-scoped) ====================

    public async Task<ParentStudentLinkDto> LinkParentToStudentAsync(Guid tenantId, CreateParentStudentLinkRequest request, CancellationToken ct = default)
    {
        var exists = await _parentStudentLinkRepository.ExistsAsync(request.ParentId, request.StudentId, tenantId, ct);
        if (exists)
            throw new ConflictException("PARENT_STUDENT_LINK_EXISTS", "Parent is already linked to this student.");

        var entity = new ParentStudentLink
        {
            TenantId = tenantId,
            ParentId = request.ParentId,
            StudentId = request.StudentId,
            IsPrimary = request.IsPrimary
        };

        var created = await _parentStudentLinkRepository.AddAsync(entity, ct);
        return MapToDto(created);
    }

    public async Task<IReadOnlyList<ParentStudentLinkDto>> ListParentStudentLinksByParentAsync(Guid tenantId, Guid parentId, CancellationToken ct = default)
    {
        var entities = await _parentStudentLinkRepository.ListByParentAsync(parentId, tenantId, ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ParentStudentLinkDto>> ListParentStudentLinksByStudentAsync(Guid tenantId, Guid studentId, CancellationToken ct = default)
    {
        var entities = await _parentStudentLinkRepository.ListByStudentAsync(studentId, tenantId, ct);
        return entities.Select(MapToDto).ToList();
    }

    public async Task UnlinkParentFromStudentAsync(Guid tenantId, Guid linkId, CancellationToken ct = default)
    {
        var entity = await _parentStudentLinkRepository.GetByIdAsync(linkId, tenantId, ct);
        if (entity == null)
            throw new NotFoundException("PARENT_STUDENT_LINK_NOT_FOUND", "Parent-student link not found.");

        await _parentStudentLinkRepository.DeleteAsync(entity, ct);
    }

    // ==================== Mapping Helpers ====================

    private static AcademicYearDto MapToDto(AcademicYear entity) => new()
    {
        Id = entity.Id,
        YearName = entity.YearName,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        IsCurrent = entity.IsCurrent
    };

    private static TermDto MapToDto(Term entity, string academicYearName) => new()
    {
        Id = entity.Id,
        AcademicYearId = entity.AcademicYearId,
        AcademicYearName = academicYearName,
        Name = entity.Name,
        TermType = entity.TermType,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        IsCurrent = entity.IsCurrent
    };

    private static GradeStageDto MapToDto(GradeStageEntity entity) => new()
    {
        Id = entity.Id,
        NameAr = entity.NameAr,
        NameEn = entity.NameEn,
        StageCode = entity.StageCode,
        StageType = entity.StageType,
        Order = entity.Order
    };

    private static GradeLevelDto MapToDto(GradeLevel entity, string stageNameAr, string stageNameEn) => new()
    {
        Id = entity.Id,
        GradeStageId = entity.GradeStageId,
        GradeStageNameAr = stageNameAr,
        GradeStageNameEn = stageNameEn,
        NameAr = entity.NameAr,
        NameEn = entity.NameEn,
        LevelNumber = entity.LevelNumber
    };

    private static ClassSectionDto MapToDto(ClassSection entity, string gradeLevelNameAr, string gradeLevelNameEn, string academicYearName) => new()
    {
        Id = entity.Id,
        TenantId = entity.TenantId,
        GradeLevelId = entity.GradeLevelId,
        GradeLevelNameAr = gradeLevelNameAr,
        GradeLevelNameEn = gradeLevelNameEn,
        AcademicYearId = entity.AcademicYearId,
        AcademicYearName = academicYearName,
        Name = entity.Name,
        Capacity = entity.Capacity,
        IsActive = entity.IsActive
    };

    private static StudentDto MapToDto(Student entity) => new()
    {
        Id = entity.Id,
        TenantId = entity.TenantId,
        NationalId = entity.NationalId,
        FirstNameAr = entity.FirstNameAr,
        LastNameAr = entity.LastNameAr,
        FirstNameEn = entity.FirstNameEn,
        LastNameEn = entity.LastNameEn,
        DateOfBirth = entity.DateOfBirth,
        Gender = entity.Gender,
        ClassSectionId = entity.ClassSectionId,
        AcademicYearId = entity.AcademicYearId,
        Status = entity.Status,
        EnrollmentDate = entity.EnrollmentDate
    };

    private static ParentDto MapToDto(Parent entity) => new()
    {
        Id = entity.Id,
        TenantId = entity.TenantId,
        FirstNameAr = entity.FirstNameAr,
        LastNameAr = entity.LastNameAr,
        FirstNameEn = entity.FirstNameEn,
        LastNameEn = entity.LastNameEn,
        Email = entity.Email,
        PhoneNumber = entity.PhoneNumber,
        NationalId = entity.NationalId,
        Relationship = entity.Relationship,
        IsPrimaryContact = entity.IsPrimaryContact
    };

    private static AdmissionApplicationDto MapToDto(AdmissionApplication entity, string gradeLevelNameAr, string academicYearName) => new()
    {
        Id = entity.Id,
        TenantId = entity.TenantId,
        StudentFirstNameAr = entity.StudentFirstNameAr,
        StudentLastNameAr = entity.StudentLastNameAr,
        StudentFirstNameEn = entity.StudentFirstNameEn,
        StudentLastNameEn = entity.StudentLastNameEn,
        StudentDateOfBirth = entity.StudentDateOfBirth,
        StudentGender = entity.StudentGender,
        StudentNationalId = entity.StudentNationalId,
        GradeLevelId = entity.GradeLevelId,
        GradeLevelNameAr = gradeLevelNameAr,
        AcademicYearId = entity.AcademicYearId,
        AcademicYearName = academicYearName,
        ParentFirstNameAr = entity.ParentFirstNameAr,
        ParentLastNameAr = entity.ParentLastNameAr,
        ParentPhoneNumber = entity.ParentPhoneNumber,
        ParentEmail = entity.ParentEmail,
        Status = entity.Status,
        ApplicationDate = entity.ApplicationDate,
        Notes = entity.Notes
    };

    private static ParentStudentLinkDto MapToDto(ParentStudentLink entity) => new()
    {
        Id = entity.Id,
        TenantId = entity.TenantId,
        ParentId = entity.ParentId,
        StudentId = entity.StudentId,
        IsPrimary = entity.IsPrimary
    };
}


