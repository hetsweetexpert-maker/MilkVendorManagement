using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class PricesController(IPriceSettingsService priceSettingsService) : Controller
{
    public async Task<IActionResult> Sell() => View(await priceSettingsService.GetSellAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Sell(PriceSettingsViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await priceSettingsService.SaveSellAsync(model);
        TempData["Success"] = "Sell prices saved.";
        return RedirectToAction(nameof(Sell));
    }

    public async Task<IActionResult> Buy() => View(await priceSettingsService.GetBuyAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(PriceSettingsViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await priceSettingsService.SaveBuyAsync(model);
        TempData["Success"] = "Purchase prices saved.";
        return RedirectToAction(nameof(Buy));
    }
}
