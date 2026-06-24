using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MilkVendorManagement.Data.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Tenants",
            columns: table => new
            {
                TenantId = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                VendorName = table.Column<string>(maxLength: 150, nullable: false),
                Mobile = table.Column<string>(maxLength: 20, nullable: false),
                Address = table.Column<string>(maxLength: 300, nullable: true),
                GoldSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                GoldPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Tenants", x => x.TenantId));

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Roles", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<int>(nullable: false),
                MobileNumber = table.Column<string>(maxLength: 20, nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true),
                UserName = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                Email = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(nullable: false),
                PasswordHash = table.Column<string>(nullable: true),
                SecurityStamp = table.Column<string>(nullable: true),
                ConcurrencyStamp = table.Column<string>(nullable: true),
                PhoneNumber = table.Column<string>(nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                TwoFactorEnabled = table.Column<bool>(nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                LockoutEnabled = table.Column<bool>(nullable: false),
                AccessFailedCount = table.Column<int>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey("FK_Users_Tenants_TenantId", x => x.TenantId, "Tenants", "TenantId", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CustomerId = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<int>(nullable: false),
                Name = table.Column<string>(maxLength: 120, nullable: false),
                Mobile = table.Column<string>(maxLength: 20, nullable: false),
                Address = table.Column<string>(maxLength: 300, nullable: true),
                Gender = table.Column<string>(maxLength: 20, nullable: false),
                GoldSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                GoldPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Customers", x => x.CustomerId));

        migrationBuilder.CreateTable(
            name: "Purchases",
            columns: table => new
            {
                PurchaseId = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<int>(nullable: false),
                PurchaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                GoldQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Purchases", x => x.PurchaseId));

        migrationBuilder.CreateTable(name: "UserRoles", columns: table => new { UserId = table.Column<int>(nullable: false), RoleId = table.Column<int>(nullable: false) }, constraints: table => { table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId }); table.ForeignKey("FK_UserRoles_Roles_RoleId", x => x.RoleId, "Roles", "Id", onDelete: ReferentialAction.Cascade); table.ForeignKey("FK_UserRoles_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateTable(name: "UserClaims", columns: table => new { Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"), UserId = table.Column<int>(nullable: false), ClaimType = table.Column<string>(nullable: true), ClaimValue = table.Column<string>(nullable: true) }, constraints: table => { table.PrimaryKey("PK_UserClaims", x => x.Id); table.ForeignKey("FK_UserClaims_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateTable(name: "UserLogins", columns: table => new { LoginProvider = table.Column<string>(maxLength: 450, nullable: false), ProviderKey = table.Column<string>(maxLength: 450, nullable: false), ProviderDisplayName = table.Column<string>(nullable: true), UserId = table.Column<int>(nullable: false) }, constraints: table => { table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey }); table.ForeignKey("FK_UserLogins_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateTable(name: "UserTokens", columns: table => new { UserId = table.Column<int>(nullable: false), LoginProvider = table.Column<string>(maxLength: 450, nullable: false), Name = table.Column<string>(maxLength: 450, nullable: false), Value = table.Column<string>(nullable: true) }, constraints: table => { table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name }); table.ForeignKey("FK_UserTokens_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateTable(name: "RoleClaims", columns: table => new { Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"), RoleId = table.Column<int>(nullable: false), ClaimType = table.Column<string>(nullable: true), ClaimValue = table.Column<string>(nullable: true) }, constraints: table => { table.PrimaryKey("PK_RoleClaims", x => x.Id); table.ForeignKey("FK_RoleClaims_Roles_RoleId", x => x.RoleId, "Roles", "Id", onDelete: ReferentialAction.Cascade); });

        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                SaleId = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<int>(nullable: false),
                CustomerId = table.Column<int>(nullable: false),
                SaleDate = table.Column<DateOnly>(type: "date", nullable: false),
                Session = table.Column<int>(nullable: false),
                GoldQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CowQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                BuffaloQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OtherQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.SaleId);
                table.ForeignKey("FK_Sales_Customers_CustomerId", x => x.CustomerId, "Customers", "CustomerId", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LedgerEntries",
            columns: table => new
            {
                LedgerId = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<int>(nullable: false),
                CustomerId = table.Column<int>(nullable: false),
                TransactionType = table.Column<int>(nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Notes = table.Column<string>(maxLength: 500, nullable: true),
                EntryDate = table.Column<DateOnly>(type: "date", nullable: false),
                CreatedDate = table.Column<DateTime>(nullable: false),
                ModifiedDate = table.Column<DateTime>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LedgerEntries", x => x.LedgerId);
                table.ForeignKey("FK_LedgerEntries_Customers_CustomerId", x => x.CustomerId, "Customers", "CustomerId", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_Customers_TenantId", "Customers", "TenantId");
        migrationBuilder.CreateIndex("IX_LedgerEntries_CustomerId", "LedgerEntries", "CustomerId");
        migrationBuilder.CreateIndex("IX_Purchases_TenantId", "Purchases", "TenantId");
        migrationBuilder.CreateIndex("IX_RoleClaims_RoleId", "RoleClaims", "RoleId");
        migrationBuilder.CreateIndex("RoleNameIndex", "Roles", "NormalizedName", unique: true, filter: "[NormalizedName] IS NOT NULL");
        migrationBuilder.CreateIndex("IX_Sales_CustomerId", "Sales", "CustomerId");
        migrationBuilder.CreateIndex("IX_Users_MobileNumber", "Users", "MobileNumber", unique: true);
        migrationBuilder.CreateIndex("IX_Users_TenantId", "Users", "TenantId");
        migrationBuilder.CreateIndex("UserNameIndex", "Users", "NormalizedUserName", unique: true, filter: "[NormalizedUserName] IS NOT NULL");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("LedgerEntries");
        migrationBuilder.DropTable("Purchases");
        migrationBuilder.DropTable("RoleClaims");
        migrationBuilder.DropTable("Sales");
        migrationBuilder.DropTable("UserClaims");
        migrationBuilder.DropTable("UserLogins");
        migrationBuilder.DropTable("UserRoles");
        migrationBuilder.DropTable("UserTokens");
        migrationBuilder.DropTable("Customers");
        migrationBuilder.DropTable("Roles");
        migrationBuilder.DropTable("Users");
        migrationBuilder.DropTable("Tenants");
    }
}
