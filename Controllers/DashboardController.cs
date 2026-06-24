using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index(DateOnly? fromDate, DateOnly? toDate)
    {
        var from = fromDate ?? DateOnly.FromDateTime(DateTime.Today);
        var to = toDate ?? DateOnly.FromDateTime(DateTime.Today);
        var model = await dashboardService.GetAsync(from, to);
        return View(model);
    }
}
