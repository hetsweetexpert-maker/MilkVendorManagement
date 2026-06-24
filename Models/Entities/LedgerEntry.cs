using MilkVendorManagement.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.Entities;

public class LedgerEntry : ITenantEntity
{
    public int LedgerId { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateOnly EntryDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public Customer Customer { get; set; } = null!;
}
