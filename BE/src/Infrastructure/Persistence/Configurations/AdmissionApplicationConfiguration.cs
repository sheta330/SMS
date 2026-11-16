using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class AdmissionApplicationConfiguration : IEntityTypeConfiguration<AdmissionApplication>
{
    public void Configure(EntityTypeBuilder<AdmissionApplication> builder)
    {
        builder.ToTable("AdmissionApplications");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.StudentFirstNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StudentLastNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StudentFirstNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StudentLastNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StudentDateOfBirth);
        builder.Property(x => x.StudentNationalId).IsRequired().HasMaxLength(20);
        builder.Property(x => x.GradeLevelId).IsRequired();
        builder.Property(x => x.AcademicYearId).IsRequired();
        builder.Property(x => x.ParentFirstNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ParentLastNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ParentPhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(x => x.ParentEmail).HasMaxLength(200);
        builder.Property(x => x.ApplicationDate).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => new { x.TenantId, x.StudentNationalId }).IsUnique();
        builder.HasIndex(x => x.GradeLevelId);
        builder.HasIndex(x => x.AcademicYearId);
        builder.HasIndex(x => x.IsDeleted);
    }
}
