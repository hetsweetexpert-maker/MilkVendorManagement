using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MilkVendorManagement.Models.Entities;

public class ApplicationUser : IdentityUser<int>
{
    public int TenantId { get; set; }

    [Required, MaxLength(20)]
    public string MobileNumber { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public Tenant Tenant { get; set; } = null!;
}
