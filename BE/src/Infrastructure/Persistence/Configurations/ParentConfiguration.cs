using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class ParentConfiguration : IEntityTypeConfiguration<Parent>
{
    public void Configure(EntityTypeBuilder<Parent> builder)
    {
        builder.ToTable("Parents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.FirstNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastNameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.FirstNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastNameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NationalId).HasMaxLength(20);
        builder.Property(x => x.Relationship).HasMaxLength(50);
        builder.Property(x => x.IsPrimaryContact).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => new { x.TenantId, x.NationalId }).IsUnique().HasFilter("[NationalId] IS NOT NULL AND [NationalId] <> ''");
        builder.HasIndex(x => x.IsDeleted);
    }
}
