using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Monitor = MegaSoft.Models.Components.Monitor;

namespace MegaSoft.Controllers;

// Контроллер для управления клавиатурами
[Authorize]
public class MonitorsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public MonitorsController(MegaSoftContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    // =====================================================================
    // ---------------------------- READ -----------------------------------
    // =====================================================================

    // Отображает список всех клавиатур
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var monitors = await _context.Monitor
            .Include(k => k.Producer)
            .ToListAsync();

        return View("GenericIndex", monitors);
    }

    // Отображает подробную информацию о выбранной клавиатуре
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var monitor = await _context.Monitor
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (monitor is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о мониторе";
        return View("GenericDetails", monitor);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    // Отображает форму для добавления новой клавиатуры
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        return View("GenericCreate", new Monitor());
    }

    // Обрабатывает создание новой клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Monitor mon, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            mon, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(mon.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(mon.ProducerId);
            ViewBag.PageTitle = "Добавить новый монитор";
            return View("GenericCreate", mon);
        }

        _context.Add(mon);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ----------------------------- EDIT ----------------------------------
    // =====================================================================

    // Отображает форму редактирования клавиатуры
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var mon = await _context.Monitor.FindAsync(id);
        if (mon is null) return NotFound();

        SetProducersDropdown(mon.ProducerId);
        return View("GenericEdit", mon);
    }

    // Обновляет данные клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Keyboard monitor,IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != monitor.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            monitor, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(monitor.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(monitor.ProducerId);
            ViewBag.PageTitle = "Редактирование клавиатуры";
            return View("GenericEdit", monitor);
        }

        try
        {
            _context.Update(monitor);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Monitor.Any(e => e.Id == monitor.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ---------------------------- DELETE ---------------------------------
    // =====================================================================

    // Отображает подтверждение удаления клавиатуры
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var monitor = await _context.Monitor
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (monitor is null) return NotFound();

        ViewBag.PageTitle = "Удаление монитора";
        return View("GenericDelete", monitor);
    }

    // Удаляет клавиатуру из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var monitor = await _context.Monitor.FindAsync(id);

        if (monitor is not null)
        {
            _context.Monitor.Remove(monitor);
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
