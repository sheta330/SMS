namespace SMS.Domain.Interfaces;

public interface ITenantEntity
{
    int TenantId { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}

public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    Guid? CreatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    Guid? UpdatedBy { get; set; }
}
