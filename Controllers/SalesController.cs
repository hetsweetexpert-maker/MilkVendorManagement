using MilkVendorManagement.Models.Enums;
using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class SalesController(ISaleService saleService) : Controller
{
    public async Task<IActionResult> Index(DateOnly? date, int? customerId, MilkSession? session)
        => View(await saleService.GetGridAsync(date, customerId, session));

    public async Task<IActionResult> Create() => View(await saleService.BuildEntryAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleEntryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var rebuilt = await saleService.BuildEntryAsync();
            model.Customers = rebuilt.Customers;
            return View(model);
        }
        await saleService.SaveAsync(model);
        TempData["Success"] = "Sale saved successfully.";
        return RedirectToAction(nameof(Index));
    }
}
