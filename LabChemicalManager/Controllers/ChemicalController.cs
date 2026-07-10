using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LabChemicalManager.Data;
using LabChemicalManager.Models;

namespace LabChemicalManager.Controllers;

[Authorize]
public class ChemicalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ChemicalController> _logger;

    public ChemicalController(ApplicationDbContext context, ILogger<ChemicalController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: Chemical
    public async Task<IActionResult> Index(string? searchString, int page = 1)
    {
        var chemicals = _context.Chemicals.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            chemicals = chemicals.Where(c => 
                c.ChemicalCode.Contains(searchString) ||
                c.ChemicalName.Contains(searchString) ||
                (c.CasNumber != null && c.CasNumber.Contains(searchString)));
        }

        chemicals = chemicals.OrderBy(c => c.ChemicalCode);
        
        const int pageSize = 10;
        var count = await chemicals.CountAsync();
        var items = await chemicals
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewData["SearchString"] = searchString;
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = (count + pageSize - 1) / pageSize;

        return View(items);
    }

    // GET: Chemical/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Chemical/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Chemical chemical)
    {
        if (ModelState.IsValid)
        {
            _context.Chemicals.Add(chemical);
            await _context.SaveChangesAsync();

            // Log audit
            var auditLog = new AuditLog
            {
                ActionType = "CREATE",
                EntityName = "Chemical",
                EntityId = chemical.Id,
                Username = User.Identity?.Name,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                Description = $"Tạo hóa chất: {chemical.ChemicalName}"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(chemical);
    }

    // GET: Chemical/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var chemical = await _context.Chemicals.FindAsync(id);
        if (chemical == null)
            return NotFound();

        return View(chemical);
    }

    // POST: Chemical/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Chemical chemical)
    {
        if (id != chemical.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            var existingChemical = await _context.Chemicals.FindAsync(id);
            if (existingChemical == null)
                return NotFound();

            var oldValue = System.Text.Json.JsonSerializer.Serialize(existingChemical);

            existingChemical.ChemicalCode = chemical.ChemicalCode;
            existingChemical.ChemicalName = chemical.ChemicalName;
            existingChemical.CasNumber = chemical.CasNumber;
            existingChemical.Manufacturer = chemical.Manufacturer;
            existingChemical.CatalogNumber = chemical.CatalogNumber;
            existingChemical.LotNumber = chemical.LotNumber;
            existingChemical.Unit = chemical.Unit;
            existingChemical.StorageLocation = chemical.StorageLocation;
            existingChemical.Shelf = chemical.Shelf;
            existingChemical.Cabinet = chemical.Cabinet;
            existingChemical.ReceiveDate = chemical.ReceiveDate;
            existingChemical.OpenDate = chemical.OpenDate;
            existingChemical.ExpiryDate = chemical.ExpiryDate;
            existingChemical.MinimumStock = chemical.MinimumStock;
            existingChemical.Remark = chemical.Remark;
            existingChemical.UpdatedAt = DateTime.Now;

            _context.Update(existingChemical);
            await _context.SaveChangesAsync();

            // Log audit
            var newValue = System.Text.Json.JsonSerializer.Serialize(existingChemical);
            var auditLog = new AuditLog
            {
                ActionType = "EDIT",
                EntityName = "Chemical",
                EntityId = id,
                Username = User.Identity?.Name,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                Description = $"Cập nhật hóa chất: {chemical.ChemicalName}"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(chemical);
    }

    // GET: Chemical/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var chemical = await _context.Chemicals.FindAsync(id);
        if (chemical == null)
            return NotFound();

        return View(chemical);
    }

    // POST: Chemical/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var chemical = await _context.Chemicals.FindAsync(id);
        if (chemical != null)
        {
            _context.Chemicals.Remove(chemical);
            await _context.SaveChangesAsync();

            // Log audit
            var auditLog = new AuditLog
            {
                ActionType = "DELETE",
                EntityName = "Chemical",
                EntityId = id,
                Username = User.Identity?.Name,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                Description = $"Xóa hóa chất: {chemical.ChemicalName}"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
