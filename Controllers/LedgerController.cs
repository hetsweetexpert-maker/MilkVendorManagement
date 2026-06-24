using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class LedgerController(ILedgerService ledgerService) : Controller
{
    public async Task<IActionResult> Index(int? customerId, DateOnly? fromDate, DateOnly? toDate)
        => View(await ledgerService.GetGridAsync(customerId, fromDate, toDate));

    public async Task<IActionResult> Create() => View(await ledgerService.BuildEntryAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LedgerEntryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var rebuilt = await ledgerService.BuildEntryAsync();
            model.Customers = rebuilt.Customers;
            return View(model);
        }
        await ledgerService.SaveAsync(model);
        TempData["Success"] = "Ledger entry saved successfully.";
        return RedirectToAction(nameof(Index));
    }
}
