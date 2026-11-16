using GradeStageEnum = SMS.Domain.Enums.GradeStage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SMS.Domain.Entities.Academic;
using SMS.Domain.Enums;
using SMS.Infrastructure.Persistence;

namespace SMS.Infrastructure.Services;

public class DatabaseSeeder : IHostedService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IServiceScopeFactory serviceScopeFactory, ILogger<DatabaseSeeder> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            await SeedGlobalReferenceDataAsync(context, cancellationToken);
            _logger.LogInformation("Database seeding completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task SeedGlobalReferenceDataAsync(AppDbContext context, CancellationToken ct)
    {
        // ==================== Academic Years ====================
        var academicYear2026 = await SeedAcademicYearAsync(context, "2026-2027",
            new DateTime(2026, 9, 20), new DateTime(2027, 6, 15), true, ct);

        var academicYear2025 = await SeedAcademicYearAsync(context, "2025-2026",
            new DateTime(2025, 9, 20), new DateTime(2026, 6, 15), false, ct);

        await context.SaveChangesAsync(ct);

        // ==================== Terms for 2026-2027 ====================
        await SeedTermAsync(context, academicYear2026.Id, "الفصل الدراسي الأول", TermType.First,
            new DateTime(2026, 9, 20), new DateTime(2027, 1, 15), true, ct);

        await SeedTermAsync(context, academicYear2026.Id, "الفصل الدراسي الثاني", TermType.Second,
            new DateTime(2027, 2, 1), new DateTime(2027, 6, 15), false, ct);

        // ==================== Terms for 2025-2026 ====================
        await SeedTermAsync(context, academicYear2025.Id, "الفصل الدراسي الأول", TermType.First,
            new DateTime(2025, 9, 20), new DateTime(2026, 1, 15), false, ct);

        await SeedTermAsync(context, academicYear2025.Id, "الفصل الدراسي الثاني", TermType.Second,
            new DateTime(2026, 2, 1), new DateTime(2026, 6, 15), false, ct);

        await context.SaveChangesAsync(ct);

        // ==================== Grade Stages (Egyptian Educational Stages) ====================
        var primaryStage = await SeedGradeStageAsync(context, "المرحلة الابتدائية", "Primary", "PRIMARY",
            GradeStageEnum.Primary, 1, ct);

        var preparatoryStage = await SeedGradeStageAsync(context, "المرحلة الإعدادية", "Preparatory", "PREPARATORY",
            GradeStageEnum.Preparatory, 2, ct);

        var secondaryStage = await SeedGradeStageAsync(context, "المرحلة الثانوية", "Secondary", "SECONDARY",
            GradeStageEnum.Secondary, 3, ct);

        await context.SaveChangesAsync(ct);

        // ==================== Grade Levels for Primary (Grades 1-6) ====================
        var primaryGrades = new[]
        {
            ("الصف الأول الابتدائي", "Grade 1", 1),
            ("الصف الثاني الابتدائي", "Grade 2", 2),
            ("الصف الثالث الابتدائي", "Grade 3", 3),
            ("الصف الرابع الابتدائي", "Grade 4", 4),
            ("الصف الخامس الابتدائي", "Grade 5", 5),
            ("الصف السادس الابتدائي", "Grade 6", 6),
        };

        foreach (var (nameAr, nameEn, level) in primaryGrades)
        {
            await SeedGradeLevelAsync(context, primaryStage.Id, nameAr, nameEn, level, ct);
        }

        // ==================== Grade Levels for Preparatory (Grades 7-9) ====================
        var preparatoryGrades = new[]
        {
            ("الصف الأول الإعدادي", "Grade 7", 7),
            ("الصف الثاني الإعدادي", "Grade 8", 8),
            ("الصف الثالث الإعدادي", "Grade 9", 9),
        };

        foreach (var (nameAr, nameEn, level) in preparatoryGrades)
        {
            await SeedGradeLevelAsync(context, preparatoryStage.Id, nameAr, nameEn, level, ct);
        }

        // ==================== Grade Levels for Secondary (Grades 10-12) ====================
        var secondaryGrades = new[]
        {
            ("الصف الأول الثانوي", "Grade 10", 10),
            ("الصف الثاني الثانوي", "Grade 11", 11),
            ("الصف الثالث الثانوي", "Grade 12", 12),
        };

        foreach (var (nameAr, nameEn, level) in secondaryGrades)
        {
            await SeedGradeLevelAsync(context, secondaryStage.Id, nameAr, nameEn, level, ct);
        }

        await context.SaveChangesAsync(ct);

        _logger.LogInformation("Egyptian academic reference data seeded: {YearCount} years, {StageCount} stages, {LevelCount} levels",
            await context.AcademicYears.CountAsync(ct),
            await context.GradeStages.CountAsync(ct),
            await context.GradeLevels.CountAsync(ct));
    }

    private async Task<AcademicYear> SeedAcademicYearAsync(AppDbContext context, string yearName, DateTime startDate, DateTime endDate, bool isCurrent, CancellationToken ct)
    {
        var existing = await context.AcademicYears.FirstOrDefaultAsync(x => x.YearName == yearName, ct);
        if (existing != null) return existing;

        var entity = new AcademicYear
        {
            YearName = yearName,
            StartDate = startDate,
            EndDate = endDate,
            IsCurrent = isCurrent
        };

        context.AcademicYears.Add(entity);
        return entity;
    }

    private async Task<Term> SeedTermAsync(AppDbContext context, Guid academicYearId, string name, TermType termType, DateTime startDate, DateTime endDate, bool isCurrent, CancellationToken ct)
    {
        var existing = await context.Terms.FirstOrDefaultAsync(x => x.AcademicYearId == academicYearId && x.TermType == termType, ct);
        if (existing != null) return existing;

        var entity = new Term
        {
            AcademicYearId = academicYearId,
            Name = name,
            TermType = termType,
            StartDate = startDate,
            EndDate = endDate,
            IsCurrent = isCurrent
        };

        context.Terms.Add(entity);
        return entity;
    }

    private async Task<SMS.Domain.Entities.Academic.GradeStage> SeedGradeStageAsync(AppDbContext context, string nameAr, string nameEn, string stageCode, GradeStageEnum stage, int order, CancellationToken ct)
    {
        var existing = await context.GradeStages.FirstOrDefaultAsync(x => x.StageCode == stageCode, ct);
        if (existing != null) return existing;

        var entity = new SMS.Domain.Entities.Academic.GradeStage
        {
            NameAr = nameAr,
            NameEn = nameEn,
            StageCode = stageCode,
            StageType = stage,
            Order = order
        };

        context.GradeStages.Add(entity);
        return entity;
    }

    private async Task<GradeLevel> SeedGradeLevelAsync(AppDbContext context, Guid gradeStageId, string nameAr, string nameEn, int levelNumber, CancellationToken ct)
    {
        var existing = await context.GradeLevels.FirstOrDefaultAsync(x => x.GradeStageId == gradeStageId && x.LevelNumber == levelNumber, ct);
        if (existing != null) return existing;

        var entity = new GradeLevel
        {
            GradeStageId = gradeStageId,
            NameAr = nameAr,
            NameEn = nameEn,
            LevelNumber = levelNumber
        };

        context.GradeLevels.Add(entity);
        return entity;
    }
}
