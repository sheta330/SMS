using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class GradeStageConfiguration : IEntityTypeConfiguration<GradeStage>
{
    public void Configure(EntityTypeBuilder<GradeStage> builder)
    {
        builder.ToTable("GradeStages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.NameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StageCode).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Order).IsRequired();
        builder.Property(x => x.StageType).IsRequired();
        builder.HasIndex(x => x.StageCode).IsUnique();
        builder.HasIndex(x => x.NameAr).IsUnique();
        builder.HasIndex(x => x.IsDeleted);
    }
}
