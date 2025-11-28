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
public class KeyboardsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public KeyboardsController(MegaSoftContext context, IFileService fileService)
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
        var keyboards = await _context.Keyboard
            .Include(k => k.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Клавиатуры";
        return View("GenericIndex", keyboards);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var keyboard = await _context.Keyboard
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (keyboard is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о клавиатуре";
        return View("GenericDetails", keyboard);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    // Отображает форму для добавления новой мыши
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        ViewBag.PageTitle = "Добавить клавиатуру"   ;
        return View("GenericCreate", new Keyboard());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Keyboard keyboard,IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(keyboard, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(keyboard.ImagePath), errorMessage ?? string.Empty);


        if (!ModelState.IsValid)
        {
            SetProducersDropdown(keyboard.ProducerId);
            ViewBag.PageTitle = "Добавить клавиатуру";
            return View("GenericCreate", keyboard);
        }

        _context.Add(keyboard);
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

        var keyboard = await _context.Keyboard.FindAsync(id);
        if (keyboard is null) return NotFound();

        SetProducersDropdown(keyboard.ProducerId);
        ViewBag.PageTitle = "Редактирование клавиатуры";
        return View("GenericEdit", keyboard);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Keyboard keyboard, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != keyboard.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(keyboard, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(keyboard.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(keyboard.ProducerId);
            ViewBag.PageTitle = "Редактирование клавиатуры";
            return View("GenericEdit", keyboard);
        }

        try
        {
            _context.Update(keyboard);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Keyboard.Any(e => e.Id == keyboard.Id))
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

        var keyboard = await _context.Keyboard
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (keyboard is null) return NotFound();

        ViewBag.PageTitle = "Удаление клавиатуры";
        return View("GenericDelete", keyboard);
    }

    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var keyboard = await _context.Keyboard.FindAsync(id);

        if (keyboard != null)
        {
            _context.Keyboard.Remove(keyboard);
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
