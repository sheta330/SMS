using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Settings;

namespace SMS.Infrastructure.Persistence.Configurations;

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.HasIndex(x => x.TenantId).IsUnique();

        builder.Property(x => x.InstitutionNameAr).IsRequired().HasMaxLength(200);
        builder.Property(x => x.InstitutionNameEn).HasMaxLength(200);
        builder.Property(x => x.LogoUrl).HasMaxLength(500);
        builder.Property(x => x.OfficialEmail).HasMaxLength(150);
        builder.Property(x => x.PhoneNumber).HasMaxLength(30);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.TaxRegistrationNumber).HasMaxLength(50);

        builder.Property(x => x.DefaultLanguage).HasMaxLength(10).HasDefaultValue("ar");
        builder.Property(x => x.TimeZoneId).IsRequired().HasMaxLength(100).HasDefaultValue("Africa/Cairo");
        builder.Property(x => x.WeekendDays).IsRequired().HasColumnType("nvarchar(max)").HasDefaultValue("[\"Friday\",\"Saturday\"]");

        builder.Property(x => x.CurrencyCode).IsRequired().HasMaxLength(10).HasDefaultValue("EGP");
        builder.Property(x => x.TaxPercentage).HasColumnType("decimal(5,2)").HasDefaultValue(0m);
        builder.Property(x => x.EnableOnlinePayments).HasDefaultValue(false);

        builder.Property(x => x.EnableSmsNotifications).HasDefaultValue(false);
        builder.Property(x => x.EnableEmailNotifications).HasDefaultValue(true);
        builder.Property(x => x.MinPasswordLength).HasDefaultValue(8);
        builder.Property(x => x.AutoBackupEnabled).HasDefaultValue(true);

        builder.Property(x => x.ExtendedPreferencesJson).HasColumnType("nvarchar(max)").HasDefaultValue("{}");

        builder.HasOne<SMS.Domain.Entities.Academic.AcademicYear>()
            .WithMany()
            .HasForeignKey(x => x.ActiveAcademicYearId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<SMS.Domain.Entities.Academic.Term>()
            .WithMany()
            .HasForeignKey(x => x.ActiveSemesterId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}