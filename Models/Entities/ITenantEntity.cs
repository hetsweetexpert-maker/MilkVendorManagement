namespace MilkVendorManagement.Models.Entities;

public interface ITenantEntity
{
    int TenantId { get; set; }
    DateTime CreatedDate { get; set; }
    DateTime? ModifiedDate { get; set; }
}
