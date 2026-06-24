using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class PurchasesController(IPurchaseService purchaseService) : Controller
{
    public async Task<IActionResult> Index(DateOnly? fromDate, DateOnly? toDate)
        => View(await purchaseService.GetGridAsync(fromDate, toDate));

    public async Task<IActionResult> Create() => View(await purchaseService.BuildEntryAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseEntryViewModel model)
    {
        if (!ModelState.IsValid) return View(await purchaseService.BuildEntryAsync());
        await purchaseService.SaveAsync(model);
        TempData["Success"] = "Purchase saved successfully.";
        return RedirectToAction(nameof(Index));
    }
}
