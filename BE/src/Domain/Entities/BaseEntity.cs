using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities;

public abstract class BaseEntity : IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public abstract class BaseTenantEntity : BaseEntity, ITenantEntity
{
    public int TenantId { get; set; }
}

public abstract class BaseGlobalEntity : BaseEntity
{
    // No TenantId - global (control-plane) entity
}

