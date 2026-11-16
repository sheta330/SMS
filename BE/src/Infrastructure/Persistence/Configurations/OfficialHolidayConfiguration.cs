using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Settings;

namespace SMS.Infrastructure.Persistence.Configurations;

public class OfficialHolidayConfiguration : IEntityTypeConfiguration<OfficialHoliday>
{
    public void Configure(EntityTypeBuilder<OfficialHoliday> builder)
    {
        builder.ToTable("OfficialHolidays");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => new { x.TenantId, x.AcademicYearId });

        builder.Property(x => x.TitleAr).IsRequired().HasMaxLength(150);
        builder.Property(x => x.TitleEn).HasMaxLength(150);

        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
        builder.Property(x => x.IsRecurringAnnually).HasDefaultValue(false);

        builder.HasOne<SMS.Domain.Entities.Academic.AcademicYear>()
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}