using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers.Components;

// Контроллер для управления материнскими платами
[Authorize]
public class MotherboardsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public MotherboardsController(MegaSoftContext context, IFileService fileService)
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
        var motherboards = await _context.Motherboard
            .Include(m => m.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Материнские платы";
        return View("GenericIndex", motherboards);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var motherboard = await _context.Motherboard
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (motherboard is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о материнской плате";
        return View("GenericDetails", motherboard);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        return View("GenericCreate", new Motherboard());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Motherboard motherboard, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(motherboard, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(motherboard.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(motherboard.ProducerId);
            ViewBag.PageTitle = "Добавить материнскую плату";
            return View("GenericCreate", motherboard);
        }

        _context.Add(motherboard);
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

        var motherboard = await _context.Motherboard.FindAsync(id);
        if (motherboard is null) return NotFound();

        SetProducersDropdown(motherboard.ProducerId);
        ViewBag.PageTitle = "Редактировать материнскую плату";
        return View("GenericEdit", motherboard);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Motherboard motherboard,IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != motherboard.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(motherboard, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(motherboard.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(motherboard.ProducerId);
            ViewBag.PageTitle = "Редактировать материнскую плату";
            return View("GenericEdit", motherboard);
        }

        try
        {
            _context.Update(motherboard);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Motherboard.Any(e => e.Id == motherboard.Id))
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

        var motherboard = await _context.Motherboard
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (motherboard is null) return NotFound();

        ViewBag.PageTitle = "Удалить материнскую плату";
        return View("GenericDelete", motherboard);
    }

    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var motherboard = await _context.Motherboard.FindAsync(id);

        if (motherboard is not null)
        {
            _context.Motherboard.Remove(motherboard);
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
