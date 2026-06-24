namespace MilkVendorManagement.Models.ViewModels;

public class DashboardFilterViewModel
{
    public DateOnly FromDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly ToDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public class DashboardViewModel : DashboardFilterViewModel
{
    public decimal TodaySale { get; set; }
    public decimal TodayPurchase { get; set; }
    public decimal SoldLiters { get; set; }
    public decimal PurchasedLiters { get; set; }
    public decimal Profit => TodaySale - TodayPurchase;
    public int TotalCustomers { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public decimal CurrentBalance => TotalDebit - TotalCredit;
}
