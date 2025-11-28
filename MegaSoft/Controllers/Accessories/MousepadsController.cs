using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers;

// Контроллер для управления ковриками для мыши (Mousepads)
[Authorize]
public class MousepadsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public MousepadsController(MegaSoftContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    // =====================================================================
    // ---------------------------- READ -----------------------------------
    // =====================================================================

    // Отображает список всех ковриков для мыши
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var mousepads = await _context.Mousepad
            .Include(m => m.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Коврики для мыши";
        return View("GenericIndex", mousepads);
    }

    // Отображает подробную информацию о выбранном коврике
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var mousepad = await _context.Mousepad
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (mousepad is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о коврике для мыши";
        return View("GenericDetails", mousepad);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    // Отображает форму для добавления нового коврика
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        ViewBag.PageTitle = "Добавить новый коврик для мыши";
        return View("GenericCreate", new Mousepad());
    }

    // Обрабатывает создание нового коврика
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Mousepad mousepad, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(mousepad, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(mousepad.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(mousepad.ProducerId);
            ViewBag.PageTitle = "Добавить новый коврик для мыши";
            return View("GenericCreate", mousepad);
        }

        _context.Add(mousepad);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ----------------------------- EDIT ----------------------------------
    // =====================================================================

    // Отображает форму редактирования коврика
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var mousepad = await _context.Mousepad.FindAsync(id);
        if (mousepad is null) return NotFound();

        SetProducersDropdown(mousepad.ProducerId);
        ViewBag.PageTitle = "Редактирование коврика для мыши";
        return View("GenericEdit", mousepad);
    }

    // Обновляет данные коврика
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Mousepad mousepad, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != mousepad.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(mousepad, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(mousepad.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(mousepad.ProducerId);
            ViewBag.PageTitle = "Редактирование коврика для мыши";
            return View("GenericEdit", mousepad);
        }

        try
        {
            _context.Update(mousepad);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Mousepad.Any(e => e.Id == mousepad.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ---------------------------- DELETE ---------------------------------
    // =====================================================================

    // Отображает подтверждение удаления коврика
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var mousepad = await _context.Mousepad
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (mousepad is null) return NotFound();

        ViewBag.PageTitle = "Удаление коврика";
        return View("GenericDelete", mousepad);
    }

    // Удаляет коврик из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var mousepad = await _context.Mousepad.FindAsync(id);

        if (mousepad is not null)
        {
            _context.Mousepad.Remove(mousepad);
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
