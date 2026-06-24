using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class PriceSettingsViewModel
{
    [Range(0, 99999)] public decimal GoldPrice { get; set; }
    [Range(0, 99999)] public decimal BuffaloPrice { get; set; }
    [Range(0, 99999)] public decimal CowPrice { get; set; }
    [Range(0, 99999)] public decimal OtherPrice { get; set; }
    public bool IsPurchase { get; set; }
}
