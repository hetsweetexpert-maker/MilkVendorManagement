namespace MilkVendorManagement.Services;

public interface ITenantService
{
    int? TenantId { get; }
    bool HasTenant { get; }
}
