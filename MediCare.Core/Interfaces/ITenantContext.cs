namespace MediCare.Core.Interfaces;

public interface ITenantContext
{
    int? CurrentTenantId { get; }
    void SetTenantId(int? tenantId);
}
