using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class ClassSectionConfiguration : IEntityTypeConfiguration<ClassSection>
{
    public void Configure(EntityTypeBuilder<ClassSection> builder)
    {
        builder.ToTable("ClassSections");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.GradeLevelId).IsRequired();
        builder.Property(x => x.AcademicYearId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Capacity).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.GradeLevelId);
        builder.HasIndex(x => x.AcademicYearId);
        builder.HasIndex(x => new { x.TenantId, x.Name, x.GradeLevelId, x.AcademicYearId }).IsUnique();
        builder.HasIndex(x => x.IsDeleted);
    }
}
