using System.Security.Claims;

namespace MilkVendorManagement.Services;

public class TenantService : ITenantService
{
    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        var value = httpContextAccessor.HttpContext?.User.FindFirstValue("TenantId");
        if (int.TryParse(value, out var tenantId))
        {
            TenantId = tenantId;
        }
    }

    public int? TenantId { get; }
    public bool HasTenant => TenantId.HasValue;
}
