using MilkVendorManagement.Models.ViewModels;
using MilkVendorManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MilkVendorManagement.Controllers;

[Authorize]
public class BillsController(IBillService billService, IPdfService pdfService) : Controller
{
    public async Task<IActionResult> Index() => View(await billService.BuildRequestAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(BillRequestViewModel request)
    {
        if (!ModelState.IsValid)
        {
            var rebuilt = await billService.BuildRequestAsync();
            request.Customers = rebuilt.Customers;
            return View("Index", request);
        }
        var bill = await billService.GenerateAsync(request);
        if (bill is null) return NotFound();
        return View("Bill", bill);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Pdf(BillRequestViewModel request)
    {
        var bill = await billService.GenerateAsync(request);
        if (bill is null) return NotFound();
        return File(pdfService.CreateBillPdf(bill), "application/pdf", $"MilkBill-{bill.CustomerName}-{bill.Month}-{bill.Year}.pdf");
    }
}
