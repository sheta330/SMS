using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class ParentStudentLinkConfiguration : IEntityTypeConfiguration<ParentStudentLink>
{
    public void Configure(EntityTypeBuilder<ParentStudentLink> builder)
    {
        builder.ToTable("ParentStudentLinks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.ParentId).IsRequired();
        builder.Property(x => x.StudentId).IsRequired();
        builder.Property(x => x.IsPrimary).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.ParentId);
        builder.HasIndex(x => x.StudentId);
        builder.HasIndex(x => new { x.TenantId, x.ParentId, x.StudentId }).IsUnique();
        builder.HasIndex(x => x.IsDeleted);
    }
}
