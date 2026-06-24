using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.Entities;

public class Customer : ITenantEntity
{
    public int CustomerId { get; set; }
    public int TenantId { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [Required, MaxLength(20)]
    public string Gender { get; set; } = string.Empty;

    public decimal GoldSalePrice { get; set; }
    public decimal CowSalePrice { get; set; }
    public decimal BuffaloSalePrice { get; set; }
    public decimal OtherSalePrice { get; set; }
    public decimal GoldPurchasePrice { get; set; }
    public decimal CowPurchasePrice { get; set; }
    public decimal BuffaloPurchasePrice { get; set; }
    public decimal OtherPurchasePrice { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
