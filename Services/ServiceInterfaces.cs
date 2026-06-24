using MilkVendorManagement.Models.Entities;
using MilkVendorManagement.Models.Enums;
using MilkVendorManagement.Models.ViewModels;

namespace MilkVendorManagement.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(DateOnly fromDate, DateOnly toDate);
}

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetAsync(int id);
    Task SaveAsync(CustomerViewModel model);
    Task DeleteAsync(int id);
}

public interface ISaleService
{
    Task<List<SaleGridItemViewModel>> GetGridAsync(DateOnly? date, int? customerId, MilkSession? session);
    Task<SaleEntryViewModel> BuildEntryAsync(int? id = null);
    Task SaveAsync(SaleEntryViewModel model);
}

public interface IPurchaseService
{
    Task<List<PurchaseGridItemViewModel>> GetGridAsync(DateOnly? fromDate, DateOnly? toDate);
    Task<PurchaseEntryViewModel> BuildEntryAsync();
    Task SaveAsync(PurchaseEntryViewModel model);
}

public interface ILedgerService
{
    Task<List<LedgerGridItemViewModel>> GetGridAsync(int? customerId, DateOnly? fromDate, DateOnly? toDate);
    Task<LedgerEntryViewModel> BuildEntryAsync();
    Task SaveAsync(LedgerEntryViewModel model);
}

public interface IBillService
{
    Task<BillRequestViewModel> BuildRequestAsync();
    Task<BillViewModel?> GenerateAsync(BillRequestViewModel request);
}

public interface IPdfService
{
    byte[] CreateBillPdf(BillViewModel bill);
}

public interface IPriceSettingsService
{
    Task<PriceSettingsViewModel> GetSellAsync();
    Task<PriceSettingsViewModel> GetBuyAsync();
    Task SaveSellAsync(PriceSettingsViewModel model);
    Task SaveBuyAsync(PriceSettingsViewModel model);
}
