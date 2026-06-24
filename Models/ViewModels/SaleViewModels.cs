using MilkVendorManagement.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class SaleEntryViewModel
{
    public int SaleId { get; set; }

    [Required]
    public DateOnly SaleDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required, Display(Name = "Customer")]
    public int CustomerId { get; set; }

    public string? CustomerName { get; set; }
    public MilkSession Session { get; set; } = DateTime.Now.Hour < 14 ? MilkSession.Morning : MilkSession.Evening;

    [Range(0, 99999)] public decimal GoldQty { get; set; }
    [Range(0, 99999)] public decimal CowQty { get; set; }
    [Range(0, 99999)] public decimal BuffaloQty { get; set; }
    [Range(0, 99999)] public decimal OtherQty { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal GoldPrice { get; set; }
    public decimal BuffaloPrice { get; set; }
    public decimal CowPrice { get; set; }
    public decimal OtherPrice { get; set; }
    public List<SelectListItem> Customers { get; set; } = [];
}

public class SaleGridItemViewModel
{
    public DateOnly SaleDate { get; set; }
    public string Customer { get; set; } = string.Empty;
    public MilkSession Session { get; set; }
    public decimal GoldQty { get; set; }
    public decimal CowQty { get; set; }
    public decimal BuffaloQty { get; set; }
    public decimal OtherQty { get; set; }
    public decimal TotalAmount { get; set; }
}
