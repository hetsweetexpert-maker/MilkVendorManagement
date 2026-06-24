using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class BillRequestViewModel
{
    [Required] public int CustomerId { get; set; }
    [Range(1, 12)] public int Month { get; set; } = DateTime.Today.Month;
    [Range(2000, 2100)] public int Year { get; set; } = DateTime.Today.Year;
    public List<SelectListItem> Customers { get; set; } = [];
}

public class BillViewModel : BillRequestViewModel
{
    public string CustomerName { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal GoldQty { get; set; }
    public decimal CowQty { get; set; }
    public decimal BuffaloQty { get; set; }
    public decimal OtherQty { get; set; }
    public decimal GoldAmount { get; set; }
    public decimal CowAmount { get; set; }
    public decimal BuffaloAmount { get; set; }
    public decimal OtherAmount { get; set; }
    public decimal TotalMilkQuantity => GoldQty + CowQty + BuffaloQty + OtherQty;
    public decimal MilkAmount => GoldAmount + CowAmount + BuffaloAmount + OtherAmount;
    public decimal PreviousBalance { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal FinalAmount => PreviousBalance + MilkAmount + Debit - Credit;
}
