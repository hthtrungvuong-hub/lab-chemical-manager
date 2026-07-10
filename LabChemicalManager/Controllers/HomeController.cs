using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LabChemicalManager.Data;
using System.Diagnostics;

namespace LabChemicalManager.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [Authorize]
    public IActionResult Index()
    {
        // Dashboard
        var totalChemicals = _context.Chemicals.Count();
        var expiredChemicals = _context.Chemicals
            .Where(c => c.ExpiryDate < DateTime.Now && c.IsActive)
            .Count();
        var expiringSoon = _context.Chemicals
            .Where(c => c.ExpiryDate >= DateTime.Now && 
                   c.ExpiryDate <= DateTime.Now.AddDays(30) && c.IsActive)
            .Count();
        var lowStockChemicals = _context.Chemicals
            .Where(c => c.CurrentStock < c.MinimumStock && c.IsActive)
            .Count();

        ViewData["TotalChemicals"] = totalChemicals;
        ViewData["ExpiredChemicals"] = expiredChemicals;
        ViewData["ExpiringChemicals"] = expiringSoon;
        ViewData["LowStockChemicals"] = lowStockChemicals;

        return View();
    }

    [AllowAnonymous]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}