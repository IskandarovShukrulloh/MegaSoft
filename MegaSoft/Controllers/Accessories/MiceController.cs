using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers;

[Authorize]
public class MiceController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public MiceController(MegaSoftContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    // =====================================================================
    // ---------------------------- READ -----------------------------------
    // =====================================================================

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var mice = await _context.Mouse
            .Include(m => m.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Мыши";
        return View("GenericIndex", mice);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var mouse = await _context.Mouse
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mouse is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о мыши";
        return View("GenericDetails", mouse);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        ViewBag.PageTitle = "Добавить новую мышь";
        return View("GenericCreate", new Mouse());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Mouse mouse, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(mouse, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(mouse.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(mouse.ProducerId);
            ViewBag.PageTitle = "Добавить новую мышь";
            return View("GenericCreate", mouse);
        }

        _context.Add(mouse);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ----------------------------- EDIT ----------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var mouse = await _context.Mouse.FindAsync(id);
        if (mouse is null) return NotFound();

        SetProducersDropdown(mouse.ProducerId);
        ViewBag.PageTitle = "Редактирование мыши";
        return View("GenericEdit", mouse);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Mouse mouse, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != mouse.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(mouse, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(mouse.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(mouse.ProducerId);
            ViewBag.PageTitle = "Редактирование мыши";
            return View("GenericEdit", mouse);
        }

        try
        {
            _context.Update(mouse);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Mouse.Any(e => e.Id == mouse.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ---------------------------- DELETE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var mouse = await _context.Mouse
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mouse is null) return NotFound();

        ViewBag.PageTitle = "Удаление мыши";
        return View("GenericDelete", mouse);
    }

    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var mouse = await _context.Mouse.FindAsync(id);

        if (mouse != null)
        {
            _context.Mouse.Remove(mouse);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ------------------------- ВСПОМОГАТЕЛЬНЫЕ ---------------------------
    // =====================================================================

    private void SetProducersDropdown(int? selectedId = null)
    {
        ViewData["ProducerId"] = new SelectList(
            _context.Producers,
            nameof(Producer.ProducerId),
            nameof(Producer.ProducerName),
            selectedId
        );
    }
}
