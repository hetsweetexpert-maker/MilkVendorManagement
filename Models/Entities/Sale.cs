using MilkVendorManagement.Models.Enums;

namespace MilkVendorManagement.Models.Entities;

public class Sale : ITenantEntity
{
    public int SaleId { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public DateOnly SaleDate { get; set; }
    public MilkSession Session { get; set; }
    public decimal GoldQty { get; set; }
    public decimal CowQty { get; set; }
    public decimal BuffaloQty { get; set; }
    public decimal OtherQty { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public Customer Customer { get; set; } = null!;
}
