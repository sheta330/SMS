using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Repositories.Academic;
using SMS.Domain.Entities.Academic;
using SMS.Infrastructure.Persistence;

namespace SMS.Infrastructure.Repositories.Academic;

// ==================== Academic Year Repository ====================

public class AcademicYearRepository : IAcademicYearRepository
{
    private readonly AppDbContext _context;
    public AcademicYearRepository(AppDbContext context) => _context = context;

    public async Task<AcademicYear?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.AcademicYears.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<AcademicYear?> GetCurrentAsync(CancellationToken ct = default)
        => await _context.AcademicYears.FirstOrDefaultAsync(x => x.IsCurrent, ct);

    public async Task<IReadOnlyList<AcademicYear>> ListAsync(AcademicYearFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.AcademicYears.AsQueryable();
        if (filter?.IsCurrent.HasValue == true)
            query = query.Where(x => x.IsCurrent == filter.IsCurrent.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.YearName.Contains(filter.Search));
        return (await query.OrderByDescending(x => x.YearName).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<AcademicYear> AddAsync(AcademicYear entity, CancellationToken ct = default)
    {
        _context.AcademicYears.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(AcademicYear entity, CancellationToken ct = default)
    {
        _context.AcademicYears.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(AcademicYear entity, CancellationToken ct = default)
    {
        _context.AcademicYears.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string yearName, CancellationToken ct = default)
        => _context.AcademicYears.AnyAsync(x => x.YearName == yearName, ct);

    public Task<bool> IsCurrentExistsAsync(CancellationToken ct = default)
        => _context.AcademicYears.AnyAsync(x => x.IsCurrent, ct);
}

// ==================== Term Repository ====================

public class TermRepository : ITermRepository
{
    private readonly AppDbContext _context;
    public TermRepository(AppDbContext context) => _context = context;

    public async Task<Term?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Terms.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Term>> ListAsync(TermFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.Terms.AsQueryable();
        if (filter?.AcademicYearId.HasValue == true)
            query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);
        if (filter?.TermType.HasValue == true)
            query = query.Where(x => x.TermType == filter.TermType.Value);
        if (filter?.IsCurrent.HasValue == true)
            query = query.Where(x => x.IsCurrent == filter.IsCurrent.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.Name.Contains(filter.Search));
        return (await query.OrderBy(x => x.TermType).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<Term> AddAsync(Term entity, CancellationToken ct = default)
    {
        _context.Terms.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(Term entity, CancellationToken ct = default)
    {
        _context.Terms.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Term entity, CancellationToken ct = default)
    {
        _context.Terms.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> IsCurrentExistsForYearAsync(Guid academicYearId, CancellationToken ct = default)
        => _context.Terms.AnyAsync(x => x.AcademicYearId == academicYearId && x.IsCurrent, ct);
}

// ==================== Grade Stage Repository ====================

public class GradeStageRepository : IGradeStageRepository
{
    private readonly AppDbContext _context;
    public GradeStageRepository(AppDbContext context) => _context = context;

    public async Task<GradeStage?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.GradeStages.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<GradeStage>> ListAsync(CancellationToken ct = default)
        => (await _context.GradeStages.OrderBy(x => x.Order).ToListAsync(ct)).AsReadOnly();

    public async Task<GradeStage> AddAsync(GradeStage entity, CancellationToken ct = default)
    {
        _context.GradeStages.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(GradeStage entity, CancellationToken ct = default)
    {
        _context.GradeStages.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(GradeStage entity, CancellationToken ct = default)
    {
        _context.GradeStages.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByCodeAsync(string stageCode, CancellationToken ct = default)
        => _context.GradeStages.AnyAsync(x => x.StageCode == stageCode, ct);

    public Task<bool> ExistsByNameArAsync(string nameAr, CancellationToken ct = default)
        => _context.GradeStages.AnyAsync(x => x.NameAr == nameAr, ct);
}

// ==================== Grade Level Repository ====================

public class GradeLevelRepository : IGradeLevelRepository
{
    private readonly AppDbContext _context;
    public GradeLevelRepository(AppDbContext context) => _context = context;

    public async Task<GradeLevel?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.GradeLevels.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<GradeLevel>> ListAsync(GradeLevelFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.GradeLevels.AsQueryable();
        if (filter?.GradeStageId.HasValue == true)
            query = query.Where(x => x.GradeStageId == filter.GradeStageId.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.NameAr.Contains(filter.Search) || x.NameEn.Contains(filter.Search));
        return (await query.OrderBy(x => x.LevelNumber).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<GradeLevel> AddAsync(GradeLevel entity, CancellationToken ct = default)
    {
        _context.GradeLevels.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(GradeLevel entity, CancellationToken ct = default)
    {
        _context.GradeLevels.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(GradeLevel entity, CancellationToken ct = default)
    {
        _context.GradeLevels.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByLevelNumberAsync(Guid gradeStageId, int levelNumber, CancellationToken ct = default)
        => _context.GradeLevels.AnyAsync(x => x.GradeStageId == gradeStageId && x.LevelNumber == levelNumber, ct);

    public async Task<IReadOnlyList<GradeLevel>> GetByStageAsync(Guid gradeStageId, CancellationToken ct = default)
        => (await _context.GradeLevels.Where(x => x.GradeStageId == gradeStageId).OrderBy(x => x.LevelNumber).ToListAsync(ct)).AsReadOnly();
}

// ==================== Class Section Repository ====================

public class ClassSectionRepository : IClassSectionRepository
{
    private readonly AppDbContext _context;
    public ClassSectionRepository(AppDbContext context) => _context = context;

    public async Task<ClassSection?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.ClassSections.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<ClassSection>> ListAsync(Guid tenantId, ClassSectionFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.ClassSections.Where(x => x.TenantId == tenantId).AsQueryable();
        if (filter?.GradeLevelId.HasValue == true)
            query = query.Where(x => x.GradeLevelId == filter.GradeLevelId.Value);
        if (filter?.AcademicYearId.HasValue == true)
            query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);
        if (filter?.IsActive.HasValue == true)
            query = query.Where(x => x.IsActive == filter.IsActive.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.Name.Contains(filter.Search));
        return (await query.OrderBy(x => x.Name).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<ClassSection> AddAsync(ClassSection entity, CancellationToken ct = default)
    {
        _context.ClassSections.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(ClassSection entity, CancellationToken ct = default)
    {
        _context.ClassSections.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ClassSection entity, CancellationToken ct = default)
    {
        _context.ClassSections.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNameAndYearAsync(Guid tenantId, string name, Guid gradeLevelId, Guid academicYearId, CancellationToken ct = default)
        => _context.ClassSections.AnyAsync(x => x.TenantId == tenantId && x.Name == name && x.GradeLevelId == gradeLevelId && x.AcademicYearId == academicYearId, ct);
}

// ==================== Student Repository ====================

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context) => _context = context;

    public async Task<Student?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.Students.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<Student?> GetByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default)
        => await _context.Students.FirstOrDefaultAsync(x => x.NationalId == nationalId && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<Student>> ListAsync(Guid tenantId, StudentFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.Students.Where(x => x.TenantId == tenantId).AsQueryable();
        if (filter?.ClassSectionId.HasValue == true)
            query = query.Where(x => x.ClassSectionId == filter.ClassSectionId.Value);
        if (filter?.AcademicYearId.HasValue == true)
            query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);
        if (filter?.Status.HasValue == true)
            query = query.Where(x => x.Status == filter.Status.Value);
        if (filter?.Gender.HasValue == true)
            query = query.Where(x => x.Gender == filter.Gender.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.FirstNameAr.Contains(filter.Search) || x.LastNameAr.Contains(filter.Search) || x.NationalId.Contains(filter.Search));
        return (await query.OrderBy(x => x.LastNameAr).ThenBy(x => x.FirstNameAr).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<Student> AddAsync(Student entity, CancellationToken ct = default)
    {
        _context.Students.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(Student entity, CancellationToken ct = default)
    {
        _context.Students.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Student entity, CancellationToken ct = default)
    {
        _context.Students.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default)
        => _context.Students.AnyAsync(x => x.NationalId == nationalId && x.TenantId == tenantId, ct);
}

// ==================== Parent Repository ====================

public class ParentRepository : IParentRepository
{
    private readonly AppDbContext _context;
    public ParentRepository(AppDbContext context) => _context = context;

    public async Task<Parent?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.Parents.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<Parent?> GetByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default)
        => await _context.Parents.FirstOrDefaultAsync(x => x.NationalId == nationalId && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<Parent>> ListAsync(Guid tenantId, ParentFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.Parents.Where(x => x.TenantId == tenantId).AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.FirstNameAr.Contains(filter.Search) || x.LastNameAr.Contains(filter.Search) || x.PhoneNumber.Contains(filter.Search));
        return (await query.OrderBy(x => x.LastNameAr).ThenBy(x => x.FirstNameAr).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<Parent> AddAsync(Parent entity, CancellationToken ct = default)
    {
        _context.Parents.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(Parent entity, CancellationToken ct = default)
    {
        _context.Parents.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Parent entity, CancellationToken ct = default)
    {
        _context.Parents.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default)
        => _context.Parents.AnyAsync(x => x.NationalId == nationalId && x.TenantId == tenantId, ct);
}

// ==================== Admission Application Repository ====================

public class AdmissionApplicationRepository : IAdmissionApplicationRepository
{
    private readonly AppDbContext _context;
    public AdmissionApplicationRepository(AppDbContext context) => _context = context;

    public async Task<AdmissionApplication?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.AdmissionApplications.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<AdmissionApplication>> ListAsync(Guid tenantId, AdmissionApplicationFilter? filter = null, CancellationToken ct = default)
    {
        var query = _context.AdmissionApplications.Where(x => x.TenantId == tenantId).AsQueryable();
        if (filter?.Status.HasValue == true)
            query = query.Where(x => x.Status == filter.Status.Value);
        if (filter?.GradeLevelId.HasValue == true)
            query = query.Where(x => x.GradeLevelId == filter.GradeLevelId.Value);
        if (filter?.AcademicYearId.HasValue == true)
            query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(x => x.StudentFirstNameAr.Contains(filter.Search) || x.StudentLastNameAr.Contains(filter.Search) || x.StudentNationalId.Contains(filter.Search));
        return (await query.OrderByDescending(x => x.ApplicationDate).ToListAsync(ct)).AsReadOnly();
    }

    public async Task<AdmissionApplication> AddAsync(AdmissionApplication entity, CancellationToken ct = default)
    {
        _context.AdmissionApplications.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task UpdateAsync(AdmissionApplication entity, CancellationToken ct = default)
    {
        _context.AdmissionApplications.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(AdmissionApplication entity, CancellationToken ct = default)
    {
        _context.AdmissionApplications.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByStudentNationalIdAsync(string studentNationalId, Guid tenantId, CancellationToken ct = default)
        => _context.AdmissionApplications.AnyAsync(x => x.StudentNationalId == studentNationalId && x.TenantId == tenantId, ct);
}

// ==================== Student Document Repository ====================

public class StudentDocumentRepository : IStudentDocumentRepository
{
    private readonly AppDbContext _context;
    public StudentDocumentRepository(AppDbContext context) => _context = context;

    public async Task<StudentDocument?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.StudentDocuments.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<StudentDocument>> ListByStudentAsync(Guid studentId, Guid tenantId, CancellationToken ct = default)
        => (await _context.StudentDocuments.Where(x => x.StudentId == studentId && x.TenantId == tenantId).OrderByDescending(x => x.UploadedAt).ToListAsync(ct)).AsReadOnly();

    public async Task<StudentDocument> AddAsync(StudentDocument entity, CancellationToken ct = default)
    {
        _context.StudentDocuments.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task DeleteAsync(StudentDocument entity, CancellationToken ct = default)
    {
        _context.StudentDocuments.Remove(entity);
        return Task.CompletedTask;
    }
}

// ==================== Parent Student Link Repository ====================

public class ParentStudentLinkRepository : IParentStudentLinkRepository
{
    private readonly AppDbContext _context;
    public ParentStudentLinkRepository(AppDbContext context) => _context = context;

    public async Task<ParentStudentLink?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.ParentStudentLinks.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<IReadOnlyList<ParentStudentLink>> ListByParentAsync(Guid parentId, Guid tenantId, CancellationToken ct = default)
        => (await _context.ParentStudentLinks.Where(x => x.ParentId == parentId && x.TenantId == tenantId).ToListAsync(ct)).AsReadOnly();

    public async Task<IReadOnlyList<ParentStudentLink>> ListByStudentAsync(Guid studentId, Guid tenantId, CancellationToken ct = default)
        => (await _context.ParentStudentLinks.Where(x => x.StudentId == studentId && x.TenantId == tenantId).ToListAsync(ct)).AsReadOnly();

    public async Task<ParentStudentLink> AddAsync(ParentStudentLink entity, CancellationToken ct = default)
    {
        _context.ParentStudentLinks.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public Task DeleteAsync(ParentStudentLink entity, CancellationToken ct = default)
    {
        _context.ParentStudentLinks.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(Guid parentId, Guid studentId, Guid tenantId, CancellationToken ct = default)
        => _context.ParentStudentLinks.AnyAsync(x => x.ParentId == parentId && x.StudentId == studentId && x.TenantId == tenantId, ct);
}
