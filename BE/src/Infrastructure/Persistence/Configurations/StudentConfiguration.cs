using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.NationalId).IsRequired().HasMaxLength(20);
        builder.Property(x => x.FirstNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.FirstNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.DateOfBirth);
        builder.Property(x => x.ClassSectionId);
        builder.Property(x => x.AcademicYearId);
        builder.Property(x => x.EnrollmentDate).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => new { x.TenantId, x.NationalId }).IsUnique();
        builder.HasIndex(x => x.ClassSectionId);
        builder.HasIndex(x => x.AcademicYearId);
        builder.HasIndex(x => x.IsDeleted);
    }
}
