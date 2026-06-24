using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class PurchaseEntryViewModel
{
    public int PurchaseId { get; set; }
    [Required] public DateOnly PurchaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(0, 99999)] public decimal GoldQty { get; set; }
    [Range(0, 99999)] public decimal CowQty { get; set; }
    [Range(0, 99999)] public decimal BuffaloQty { get; set; }
    [Range(0, 99999)] public decimal OtherQty { get; set; }
    public decimal GoldPrice { get; set; }
    public decimal BuffaloPrice { get; set; }
    public decimal CowPrice { get; set; }
    public decimal OtherPrice { get; set; }
}

public class PurchaseGridItemViewModel : PurchaseEntryViewModel
{
    public decimal TotalQty => GoldQty + CowQty + BuffaloQty + OtherQty;
}
