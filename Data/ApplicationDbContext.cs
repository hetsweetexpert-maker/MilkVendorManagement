using MilkVendorManagement.Models.Entities;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MilkVendorManagement.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    private readonly ITenantService _tenantService;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<IdentityRole<int>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");

        builder.Entity<Tenant>().HasKey(x => x.TenantId);
        builder.Entity<Customer>().HasKey(x => x.CustomerId);
        builder.Entity<Sale>().HasKey(x => x.SaleId);
        builder.Entity<Purchase>().HasKey(x => x.PurchaseId);
        builder.Entity<LedgerEntry>().HasKey(x => x.LedgerId);

        builder.Entity<Customer>().HasQueryFilter(x => !_tenantService.HasTenant || x.TenantId == _tenantService.TenantId);
        builder.Entity<Sale>().HasQueryFilter(x => !_tenantService.HasTenant || x.TenantId == _tenantService.TenantId);
        builder.Entity<Purchase>().HasQueryFilter(x => !_tenantService.HasTenant || x.TenantId == _tenantService.TenantId);
        builder.Entity<LedgerEntry>().HasQueryFilter(x => !_tenantService.HasTenant || x.TenantId == _tenantService.TenantId);

        ConfigureMoney<Tenant>(builder);
        ConfigureMoney<Customer>(builder);
        ConfigureMoney<Sale>(builder);
        ConfigureMoney<Purchase>(builder);
        ConfigureMoney<LedgerEntry>(builder);

        builder.Entity<ApplicationUser>()
            .HasIndex(x => x.MobileNumber)
            .IsUnique();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditAndTenant();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditAndTenant();
        return base.SaveChanges();
    }

    private void ApplyAuditAndTenant()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = now;
                if (_tenantService.TenantId.HasValue)
                {
                    entry.Entity.TenantId = _tenantService.TenantId.Value;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedDate = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Tenant>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedDate = now;
            if (entry.State == EntityState.Modified) entry.Entity.ModifiedDate = now;
        }

        foreach (var entry in ChangeTracker.Entries<ApplicationUser>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedDate = now;
            if (entry.State == EntityState.Modified) entry.Entity.ModifiedDate = now;
        }
    }

    private static void ConfigureMoney<TEntity>(ModelBuilder builder) where TEntity : class
    {
        foreach (var property in typeof(TEntity).GetProperties().Where(p => p.PropertyType == typeof(decimal)))
        {
            builder.Entity<TEntity>().Property(property.Name).HasPrecision(18, 2);
        }
    }
}
