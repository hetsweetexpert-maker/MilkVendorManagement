using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class CustomersController(ICustomerService customerService) : Controller
{
    public async Task<IActionResult> Index() => View(await customerService.GetAllAsync());

    public IActionResult Create() => View("Form", new CustomerViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        await customerService.SaveAsync(model);
        TempData["Success"] = "Customer saved successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await customerService.GetAsync(id);
        if (customer is null) return NotFound();
        return View("Form", new CustomerViewModel
        {
            CustomerId = customer.CustomerId,
            Name = customer.Name,
            Mobile = customer.Mobile,
            Address = customer.Address,
            Gender = customer.Gender,
            GoldSalePrice = customer.GoldSalePrice,
            CowSalePrice = customer.CowSalePrice,
            BuffaloSalePrice = customer.BuffaloSalePrice,
            OtherSalePrice = customer.OtherSalePrice,
            GoldPurchasePrice = customer.GoldPurchasePrice,
            CowPurchasePrice = customer.CowPurchasePrice,
            BuffaloPurchasePrice = customer.BuffaloPurchasePrice,
            OtherPurchasePrice = customer.OtherPurchasePrice
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CustomerViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        await customerService.SaveAsync(model);
        TempData["Success"] = "Customer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await customerService.DeleteAsync(id);
        TempData["Success"] = "Customer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
