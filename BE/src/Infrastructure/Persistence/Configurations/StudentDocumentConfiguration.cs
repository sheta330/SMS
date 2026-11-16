using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities.Academic;

namespace SMS.Infrastructure.Persistence.Configurations;

public class StudentDocumentConfiguration : IEntityTypeConfiguration<StudentDocument>
{
    public void Configure(EntityTypeBuilder<StudentDocument> builder)
    {
        builder.ToTable("StudentDocuments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.StudentId).IsRequired();
        builder.Property(x => x.DocumentType).IsRequired().HasMaxLength(50);
        builder.Property(x => x.FileName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.FilePath).IsRequired().HasMaxLength(500);
        builder.Property(x => x.FileSize).IsRequired();
        builder.Property(x => x.UploadedAt).IsRequired();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.StudentId);
        builder.HasIndex(x => x.IsDeleted);
    }
}
