using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class CustomerViewModel
{
    public int CustomerId { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [Required]
    public string Gender { get; set; } = "Male";

    [Range(0, 99999)] public decimal GoldSalePrice { get; set; }
    [Range(0, 99999)] public decimal CowSalePrice { get; set; }
    [Range(0, 99999)] public decimal BuffaloSalePrice { get; set; }
    [Range(0, 99999)] public decimal OtherSalePrice { get; set; }
    [Range(0, 99999)] public decimal GoldPurchasePrice { get; set; }
    [Range(0, 99999)] public decimal CowPurchasePrice { get; set; }
    [Range(0, 99999)] public decimal BuffaloPurchasePrice { get; set; }
    [Range(0, 99999)] public decimal OtherPurchasePrice { get; set; }
}
