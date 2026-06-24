using MilkVendorManagement.Data;
using MilkVendorManagement.Models.Entities;
using MilkVendorManagement.Models.Enums;
using MilkVendorManagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace MilkVendorManagement.Services;

public class DashboardService(ApplicationDbContext db, ITenantService tenantService) : IDashboardService
{
    public async Task<DashboardViewModel> GetAsync(DateOnly fromDate, DateOnly toDate)
    {
        var sales = db.Sales.Where(x => x.SaleDate >= fromDate && x.SaleDate <= toDate);
        var ledgers = db.LedgerEntries.Where(x => x.EntryDate >= fromDate && x.EntryDate <= toDate);
        var purchaseRows = await db.Purchases.Where(x => x.PurchaseDate >= fromDate && x.PurchaseDate <= toDate).ToListAsync();
        var tenant = tenantService.TenantId.HasValue ? await db.Tenants.FirstOrDefaultAsync(x => x.TenantId == tenantService.TenantId.Value) : null;
        var purchaseAmount = tenant is null
            ? 0
            : purchaseRows.Sum(x => (x.GoldQty / 1000) * tenant.GoldPurchasePrice
                + (x.CowQty / 1000) * tenant.CowPurchasePrice
                + (x.BuffaloQty / 1000) * tenant.BuffaloPurchasePrice
                + (x.OtherQty / 1000) * tenant.OtherPurchasePrice);
        return new DashboardViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            TodaySale = await sales.SumAsync(x => x.TotalAmount),
            TodayPurchase = purchaseAmount,
            SoldLiters = await sales.SumAsync(x => (x.GoldQty + x.CowQty + x.BuffaloQty + x.OtherQty) / 1000),
            PurchasedLiters = purchaseRows.Sum(x => (x.GoldQty + x.CowQty + x.BuffaloQty + x.OtherQty) / 1000),
            TotalCustomers = await db.Customers.CountAsync(),
            TotalDebit = await ledgers.Where(x => x.TransactionType == TransactionType.Debit).SumAsync(x => x.Amount),
            TotalCredit = await ledgers.Where(x => x.TransactionType == TransactionType.Credit).SumAsync(x => x.Amount)
        };
    }
}

public class CustomerService(ApplicationDbContext db) : ICustomerService
{
    public Task<List<Customer>> GetAllAsync() => db.Customers.OrderBy(x => x.Name).ToListAsync();
    public Task<Customer?> GetAsync(int id) => db.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);

    public async Task SaveAsync(CustomerViewModel model)
    {
        var customer = model.CustomerId == 0 ? new Customer() : await GetAsync(model.CustomerId) ?? new Customer();
        customer.Name = model.Name;
        customer.Mobile = model.Mobile;
        customer.Address = model.Address;
        customer.Gender = model.Gender;
        customer.GoldSalePrice = model.GoldSalePrice;
        customer.CowSalePrice = model.CowSalePrice;
        customer.BuffaloSalePrice = model.BuffaloSalePrice;
        customer.OtherSalePrice = model.OtherSalePrice;
        customer.GoldPurchasePrice = model.GoldPurchasePrice;
        customer.CowPurchasePrice = model.CowPurchasePrice;
        customer.BuffaloPurchasePrice = model.BuffaloPurchasePrice;
        customer.OtherPurchasePrice = model.OtherPurchasePrice;
        if (model.CustomerId == 0) db.Customers.Add(customer);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await GetAsync(id);
        if (customer is null) return;
        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
    }
}

public class SaleService(ApplicationDbContext db, ITenantService tenantService) : ISaleService
{
    public async Task<SaleEntryViewModel> BuildEntryAsync(int? id = null)
    {
        var tenant = await db.Tenants.FirstAsync(x => x.TenantId == tenantService.TenantId);
        var model = new SaleEntryViewModel
        {
            GoldPrice = tenant.GoldSalePrice,
            BuffaloPrice = tenant.BuffaloSalePrice,
            CowPrice = tenant.CowSalePrice,
            OtherPrice = tenant.OtherSalePrice
        };
        if (id.HasValue)
        {
            var sale = await db.Sales.Include(x => x.Customer).FirstOrDefaultAsync(x => x.SaleId == id.Value);
            if (sale is not null)
            {
                model = new SaleEntryViewModel
                {
                    SaleId = sale.SaleId,
                    SaleDate = sale.SaleDate,
                    CustomerId = sale.CustomerId,
                    CustomerName = sale.Customer.Name,
                    Session = sale.Session,
                    GoldQty = sale.GoldQty,
                    CowQty = sale.CowQty,
                    BuffaloQty = sale.BuffaloQty,
                    OtherQty = sale.OtherQty,
                    TotalAmount = sale.TotalAmount,
                    GoldPrice = tenant.GoldSalePrice,
                    BuffaloPrice = tenant.BuffaloSalePrice,
                    CowPrice = tenant.CowSalePrice,
                    OtherPrice = tenant.OtherSalePrice
                };
            }
        }
        model.Customers = await CustomerOptionsAsync();
        return model;
    }

    public async Task<List<SaleGridItemViewModel>> GetGridAsync(DateOnly? date, int? customerId, MilkSession? session)
    {
        var query = db.Sales.Include(x => x.Customer).AsQueryable();
        if (date.HasValue) query = query.Where(x => x.SaleDate == date);
        if (customerId.HasValue) query = query.Where(x => x.CustomerId == customerId);
        if (session.HasValue) query = query.Where(x => x.Session == session);
        return await query.OrderByDescending(x => x.SaleDate).ThenBy(x => x.Customer.Name)
            .Select(x => new SaleGridItemViewModel
            {
                SaleDate = x.SaleDate,
                Customer = x.Customer.Name,
                Session = x.Session,
                GoldQty = x.GoldQty,
                CowQty = x.CowQty,
                BuffaloQty = x.BuffaloQty,
                OtherQty = x.OtherQty,
                TotalAmount = x.TotalAmount
            }).ToListAsync();
    }

    public async Task SaveAsync(SaleEntryViewModel model)
    {
        var customer = await db.Customers.FirstAsync(x => x.CustomerId == model.CustomerId);
        var tenant = await db.Tenants.FirstAsync(x => x.TenantId == tenantService.TenantId);
        var goldPrice = customer.GoldSalePrice > 0 ? customer.GoldSalePrice : tenant.GoldSalePrice;
        var cowPrice = customer.CowSalePrice > 0 ? customer.CowSalePrice : tenant.CowSalePrice;
        var buffaloPrice = customer.BuffaloSalePrice > 0 ? customer.BuffaloSalePrice : tenant.BuffaloSalePrice;
        var otherPrice = customer.OtherSalePrice > 0 ? customer.OtherSalePrice : tenant.OtherSalePrice;
        var total = (model.GoldQty / 1000) * goldPrice
            + (model.CowQty / 1000) * cowPrice
            + (model.BuffaloQty / 1000) * buffaloPrice
            + (model.OtherQty / 1000) * otherPrice;
        var sale = model.SaleId == 0 ? new Sale() : await db.Sales.FirstAsync(x => x.SaleId == model.SaleId);
        sale.SaleDate = model.SaleDate;
        sale.CustomerId = model.CustomerId;
        sale.Session = model.Session;
        sale.GoldQty = model.GoldQty;
        sale.CowQty = model.CowQty;
        sale.BuffaloQty = model.BuffaloQty;
        sale.OtherQty = model.OtherQty;
        sale.TotalAmount = total;
        if (model.SaleId == 0) db.Sales.Add(sale);
        await db.SaveChangesAsync();
    }

    private Task<List<SelectListItem>> CustomerOptionsAsync() => db.Customers.OrderBy(x => x.Name)
        .Select(x => new SelectListItem(x.CustomerId + " - " + x.Name, x.CustomerId.ToString())).ToListAsync();
}

public class PurchaseService(ApplicationDbContext db, ITenantService tenantService) : IPurchaseService
{
    public async Task<List<PurchaseGridItemViewModel>> GetGridAsync(DateOnly? fromDate, DateOnly? toDate)
    {
        var query = db.Purchases.AsQueryable();
        if (fromDate.HasValue) query = query.Where(x => x.PurchaseDate >= fromDate);
        if (toDate.HasValue) query = query.Where(x => x.PurchaseDate <= toDate);
        return await query.OrderByDescending(x => x.PurchaseDate).Select(x => new PurchaseGridItemViewModel
        {
            PurchaseId = x.PurchaseId,
            PurchaseDate = x.PurchaseDate,
            GoldQty = x.GoldQty,
            CowQty = x.CowQty,
            BuffaloQty = x.BuffaloQty,
            OtherQty = x.OtherQty
        }).ToListAsync();
    }

    public async Task SaveAsync(PurchaseEntryViewModel model)
    {
        db.Purchases.Add(new Purchase
        {
            PurchaseDate = model.PurchaseDate,
            GoldQty = model.GoldQty,
            CowQty = model.CowQty,
            BuffaloQty = model.BuffaloQty,
            OtherQty = model.OtherQty
        });
        await db.SaveChangesAsync();
    }

    public async Task<PurchaseEntryViewModel> BuildEntryAsync()
    {
        var tenant = await db.Tenants.FirstAsync(x => x.TenantId == tenantService.TenantId);
        return new PurchaseEntryViewModel
        {
            PurchaseDate = DateOnly.FromDateTime(DateTime.Today),
            GoldPrice = tenant.GoldPurchasePrice,
            BuffaloPrice = tenant.BuffaloPurchasePrice,
            CowPrice = tenant.CowPurchasePrice,
            OtherPrice = tenant.OtherPurchasePrice
        };
    }
}

public class LedgerService(ApplicationDbContext db) : ILedgerService
{
    public async Task<LedgerEntryViewModel> BuildEntryAsync() => new()
    {
        Customers = await db.Customers.OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.CustomerId + " - " + x.Name, x.CustomerId.ToString())).ToListAsync()
    };

    public async Task<List<LedgerGridItemViewModel>> GetGridAsync(int? customerId, DateOnly? fromDate, DateOnly? toDate)
    {
        var query = db.LedgerEntries.Include(x => x.Customer).AsQueryable();
        if (customerId.HasValue) query = query.Where(x => x.CustomerId == customerId);
        if (fromDate.HasValue) query = query.Where(x => x.EntryDate >= fromDate);
        if (toDate.HasValue) query = query.Where(x => x.EntryDate <= toDate);
        var rows = await query.OrderBy(x => x.EntryDate).ThenBy(x => x.LedgerId).ToListAsync();
        decimal running = 0;
        return rows.Select(x =>
        {
            running += x.TransactionType == TransactionType.Debit ? x.Amount : -x.Amount;
            return new LedgerGridItemViewModel
            {
                EntryDate = x.EntryDate,
                Customer = x.Customer.Name,
                Debit = x.TransactionType == TransactionType.Debit ? x.Amount : 0,
                Credit = x.TransactionType == TransactionType.Credit ? x.Amount : 0,
                Notes = x.Notes,
                RunningBalance = running
            };
        }).ToList();
    }

    public async Task SaveAsync(LedgerEntryViewModel model)
    {
        db.LedgerEntries.Add(new LedgerEntry
        {
            EntryDate = model.EntryDate,
            CustomerId = model.CustomerId,
            TransactionType = model.TransactionType,
            Amount = model.Amount,
            Notes = model.Notes
        });
        await db.SaveChangesAsync();
    }
}

public class BillService(ApplicationDbContext db) : IBillService
{
    public async Task<BillRequestViewModel> BuildRequestAsync() => new()
    {
        Customers = await db.Customers.OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.CustomerId + " - " + x.Name, x.CustomerId.ToString())).ToListAsync()
    };

    public async Task<BillViewModel?> GenerateAsync(BillRequestViewModel request)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId);
        if (customer is null) return null;
        var start = new DateOnly(request.Year, request.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var sales = await db.Sales.Where(x => x.CustomerId == request.CustomerId && x.SaleDate >= start && x.SaleDate <= end).ToListAsync();
        var previous = await db.LedgerEntries.Where(x => x.CustomerId == request.CustomerId && x.EntryDate < start)
            .SumAsync(x => x.TransactionType == TransactionType.Debit ? x.Amount : -x.Amount);
        var debit = await db.LedgerEntries.Where(x => x.CustomerId == request.CustomerId && x.EntryDate >= start && x.EntryDate <= end && x.TransactionType == TransactionType.Debit).SumAsync(x => x.Amount);
        var credit = await db.LedgerEntries.Where(x => x.CustomerId == request.CustomerId && x.EntryDate >= start && x.EntryDate <= end && x.TransactionType == TransactionType.Credit).SumAsync(x => x.Amount);
        var gold = sales.Sum(x => x.GoldQty);
        var cow = sales.Sum(x => x.CowQty);
        var buffalo = sales.Sum(x => x.BuffaloQty);
        var other = sales.Sum(x => x.OtherQty);
        var model = new BillViewModel
        {
            CustomerId = request.CustomerId,
            Month = request.Month,
            Year = request.Year,
            Customers = await BuildRequestAsync().ContinueWith(t => t.Result.Customers),
            CustomerName = customer.Name,
            Mobile = customer.Mobile,
            Address = customer.Address,
            GoldQty = gold,
            CowQty = cow,
            BuffaloQty = buffalo,
            OtherQty = other,
            GoldAmount = (gold / 1000) * customer.GoldSalePrice,
            CowAmount = (cow / 1000) * customer.CowSalePrice,
            BuffaloAmount = (buffalo / 1000) * customer.BuffaloSalePrice,
            OtherAmount = (other / 1000) * customer.OtherSalePrice,
            PreviousBalance = previous,
            Debit = debit,
            Credit = credit
        };
        return model;
    }
}

public class SimplePdfService : IPdfService
{
    public byte[] CreateBillPdf(BillViewModel bill)
    {
        var text = $"Milk Bill\nCustomer: {bill.CustomerName}\nMonth: {bill.Month}/{bill.Year}\nTotal Qty: {bill.TotalMilkQuantity:0.##}\nMilk Amount: {bill.MilkAmount:0.00}\nPrevious Balance: {bill.PreviousBalance:0.00}\nDebit: {bill.Debit:0.00}\nCredit: {bill.Credit:0.00}\nFinal Amount: {bill.FinalAmount:0.00}";
        var stream = new MemoryStream();
        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>"
        };
        var content = "BT /F1 14 Tf 50 740 Td " + string.Join(" Tj T* ", text.Split('\n').Select(EscapePdf)) + " Tj ET";
        objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}\nendstream");
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
        Write(stream, "%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(stream.Position);
            Write(stream, $"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }
        var xref = stream.Position;
        Write(stream, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1)) Write(stream, $"{offset:0000000000} 00000 n \n");
        Write(stream, $"trailer << /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
        return stream.ToArray();
    }

    private static string EscapePdf(string value) => "(" + value.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)") + ")";
    private static void Write(Stream stream, string value) => stream.Write(Encoding.ASCII.GetBytes(value));
}

public class PriceSettingsService(ApplicationDbContext db, ITenantService tenantService) : IPriceSettingsService
{
    public async Task<PriceSettingsViewModel> GetSellAsync()
    {
        var tenant = await CurrentTenantAsync();
        return new PriceSettingsViewModel
        {
            GoldPrice = tenant.GoldSalePrice,
            BuffaloPrice = tenant.BuffaloSalePrice,
            CowPrice = tenant.CowSalePrice,
            OtherPrice = tenant.OtherSalePrice
        };
    }

    public async Task<PriceSettingsViewModel> GetBuyAsync()
    {
        var tenant = await CurrentTenantAsync();
        return new PriceSettingsViewModel
        {
            IsPurchase = true,
            GoldPrice = tenant.GoldPurchasePrice,
            BuffaloPrice = tenant.BuffaloPurchasePrice,
            CowPrice = tenant.CowPurchasePrice,
            OtherPrice = tenant.OtherPurchasePrice
        };
    }

    public async Task SaveSellAsync(PriceSettingsViewModel model)
    {
        var tenant = await CurrentTenantAsync();
        tenant.GoldSalePrice = model.GoldPrice;
        tenant.BuffaloSalePrice = model.BuffaloPrice;
        tenant.CowSalePrice = model.CowPrice;
        tenant.OtherSalePrice = model.OtherPrice;
        await db.SaveChangesAsync();
    }

    public async Task SaveBuyAsync(PriceSettingsViewModel model)
    {
        var tenant = await CurrentTenantAsync();
        tenant.GoldPurchasePrice = model.GoldPrice;
        tenant.BuffaloPurchasePrice = model.BuffaloPrice;
        tenant.CowPurchasePrice = model.CowPrice;
        tenant.OtherPurchasePrice = model.OtherPrice;
        await db.SaveChangesAsync();
    }

    private async Task<Tenant> CurrentTenantAsync()
    {
        var id = tenantService.TenantId ?? throw new InvalidOperationException("Tenant is not available.");
        return await db.Tenants.FirstAsync(x => x.TenantId == id);
    }
}
