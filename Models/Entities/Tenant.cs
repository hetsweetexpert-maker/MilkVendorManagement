using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.Entities;

public class Tenant
{
    public int TenantId { get; set; }

    [Required, MaxLength(150)]
    public string VendorName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    public decimal GoldSalePrice { get; set; } = 100;
    public decimal CowSalePrice { get; set; } = 60;
    public decimal BuffaloSalePrice { get; set; } = 80;
    public decimal OtherSalePrice { get; set; } = 50;
    public decimal GoldPurchasePrice { get; set; } = 90;
    public decimal CowPurchasePrice { get; set; } = 55;
    public decimal BuffaloPurchasePrice { get; set; } = 70;
    public decimal OtherPurchasePrice { get; set; } = 45;

    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
