namespace MilkVendorManagement.Models.Entities;

public class Purchase : ITenantEntity
{
    public int PurchaseId { get; set; }
    public int TenantId { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public decimal GoldQty { get; set; }
    public decimal CowQty { get; set; }
    public decimal BuffaloQty { get; set; }
    public decimal OtherQty { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
