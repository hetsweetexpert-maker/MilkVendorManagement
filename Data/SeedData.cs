using MilkVendorManagement.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MilkVendorManagement.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        try
        {
            await db.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database migration/seed skipped: {ex.Message}");
            return;
        }

        if (await db.Tenants.AnyAsync()) return;

        var jigar = new Tenant { VendorName = "Jigar Milk Vendor", Mobile = "9999999991", Address = "Main Road" };
        var hiren = new Tenant { VendorName = "Hiren Milk Vendor", Mobile = "9999999992", Address = "Market Road" };
        db.Tenants.AddRange(jigar, hiren);
        await db.SaveChangesAsync();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await CreateUserAsync(userManager, jigar.TenantId, "9999999991", "Pass123");
        await CreateUserAsync(userManager, hiren.TenantId, "9999999992", "Pass123");
    }

    private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager, int tenantId, string mobile, string password)
    {
        var user = new ApplicationUser
        {
            UserName = mobile,
            MobileNumber = mobile,
            PhoneNumber = mobile,
            TenantId = tenantId,
            PhoneNumberConfirmed = true
        };
        await userManager.CreateAsync(user, password);
    }
}
