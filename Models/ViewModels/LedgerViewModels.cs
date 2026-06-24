using MilkVendorManagement.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.ViewModels;

public class LedgerEntryViewModel
{
    public int LedgerId { get; set; }
    [Required] public DateOnly EntryDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required] public int CustomerId { get; set; }
    public TransactionType TransactionType { get; set; }
    [Range(0.01, 9999999)] public decimal Amount { get; set; }
    [MaxLength(500)] public string? Notes { get; set; }
    public List<SelectListItem> Customers { get; set; } = [];
}

public class LedgerGridItemViewModel
{
    public DateOnly EntryDate { get; set; }
    public string Customer { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Notes { get; set; }
    public decimal RunningBalance { get; set; }
}
