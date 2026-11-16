using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class GradeLevelConfiguration : IEntityTypeConfiguration<GradeLevel>
{
    public void Configure(EntityTypeBuilder<GradeLevel> builder)
    {
        builder.ToTable("GradeLevels");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.GradeStageId).IsRequired();
        builder.Property(x => x.NameAr).IsRequired().HasMaxLength(100);
        builder.Property(x => x.NameEn).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LevelNumber).IsRequired();
        builder.HasIndex(x => x.GradeStageId);
        builder.HasIndex(x => new { x.GradeStageId, x.LevelNumber }).IsUnique();
        builder.HasIndex(x => x.IsDeleted);
    }
}
