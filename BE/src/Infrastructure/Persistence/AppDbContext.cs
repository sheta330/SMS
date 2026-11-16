using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces.Services;
using SMS.Domain.Entities;
using SMS.Domain.Entities.Academic;
using SMS.Domain.Entities.Auth;
using SMS.Domain.Entities.Settings;
using SMS.Domain.Interfaces;
using System.Linq.Expressions;
using System.Reflection;

namespace SMS.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserService _currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ICurrentUserService currentUser)
        : base(options)
    {
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    // Auth entities
    public DbSet<User> Users => Set<User>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserTenant> UserTenants => Set<UserTenant>();
    public DbSet<LinkingCode> LinkingCodes => Set<LinkingCode>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Academic entities (Global - no tenant isolation)
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Term> Terms => Set<Term>();
    public DbSet<GradeStage> GradeStages => Set<GradeStage>();
    public DbSet<GradeLevel> GradeLevels => Set<GradeLevel>();

    // System settings entities (Tenant-scoped)
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<OfficialHoliday> OfficialHolidays => Set<OfficialHoliday>();

    // Academic entities (Tenant-scoped)
    public DbSet<ClassSection> ClassSections => Set<ClassSection>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<AdmissionApplication> AdmissionApplications => Set<AdmissionApplication>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<ParentStudentLink> ParentStudentLinks => Set<ParentStudentLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;
            if (clrType is null) continue;

            // Soft-delete global filter for all ISoftDeletable entities
            if (typeof(ISoftDeletable).IsAssignableFrom(clrType))
            {
                var method = typeof(AppDbContext).GetMethod(nameof(ApplySoftDeleteFilter),
                    BindingFlags.NonPublic | BindingFlags.Static)!
                    .MakeGenericMethod(clrType);
                method.Invoke(null, new object[] { modelBuilder });
            }

            // Tenant filter for Guid-based TenantId entities (Module 1 academic entities)
            // Skip junction/linking tables (e.g., UserTenant) that should not be tenant-filtered
            var isLinkingTable = clrType.Name == nameof(SMS.Domain.Entities.Auth.UserTenant) ||
                                 clrType.Name == nameof(SMS.Domain.Entities.Academic.ParentStudentLink);
            var tenantIdProp = clrType.GetProperty("TenantId");
            if (tenantIdProp != null && tenantIdProp.PropertyType == typeof(Guid) &&
                !typeof(SMS.Domain.Interfaces.ITenantEntity).IsAssignableFrom(clrType) &&
                !isLinkingTable)
            {
                switch (clrType.Name)
                {
                    case nameof(SMS.Domain.Entities.Academic.Student):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.Student>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Academic.Parent):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.Parent>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Academic.AdmissionApplication):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.AdmissionApplication>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Academic.StudentDocument):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.StudentDocument>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Academic.ParentStudentLink):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.ParentStudentLink>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Academic.ClassSection):
                        modelBuilder.Entity<SMS.Domain.Entities.Academic.ClassSection>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Settings.SystemSetting):
                        modelBuilder.Entity<SMS.Domain.Entities.Settings.SystemSetting>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                    case nameof(SMS.Domain.Entities.Settings.OfficialHoliday):
                        modelBuilder.Entity<SMS.Domain.Entities.Settings.OfficialHoliday>().HasQueryFilter(e => _tenantContext.TenantId == null || (e.TenantId == _tenantContext.TenantId.Value));
                        break;
                }
            }
        }
    }

    private static void ApplySoftDeleteFilter<TEntity>(ModelBuilder builder) where TEntity : class, ISoftDeletable
    {
        builder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedBy = _currentUser.UserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedBy = _currentUser.UserId;
            }
        }

        // Auto-stamp Guid TenantId for Module 1 academic entities
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                var tenantIdProp = entry.Entity.GetType().GetProperty("TenantId");
                if (tenantIdProp != null && tenantIdProp.PropertyType == typeof(Guid))
                {
                    var currentVal = tenantIdProp.GetValue(entry.Entity);
                    if (currentVal != null && (Guid)currentVal == Guid.Empty && _tenantContext.TenantId.HasValue)
                    {
                        tenantIdProp.SetValue(entry.Entity, _tenantContext.TenantId.Value);
                    }
                }
            }
        }

        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

