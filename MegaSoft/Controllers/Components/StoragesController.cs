using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers;

// Контроллер для управления клавиатурами
[Authorize]
public class StoragesController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public StoragesController(MegaSoftContext context, IFileService fileService)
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
        var storages = await _context.Storage
            .Include(k => k.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Накопители";
        return View("GenericIndex", storages);
    }

    // Отображает подробную информацию о выбранной клавиатуре
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var storage = await _context.Storage
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (storage is null) return NotFound();
        ViewBag.PageTitle = "Подробнее о накопителе";
        return View("GenericDetails", storage);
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
        ViewBag.PageTitle = "Добавить новый накопитель";
        return View("GenericCreate", new Storage());
    }

    // Обрабатывает создание новой клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Storage storage, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            storage, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(storage.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(storage.ProducerId);
            ViewBag.PageTitle = "Добавить новый накопитель";
            return View("GenericCreate", storage);
        }

        _context.Add(storage);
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

        var storage = await _context.Storage.FindAsync(id);
        if (storage is null) return NotFound();

        SetProducersDropdown(storage.ProducerId);
        ViewBag.PageTitle = "Редактировать накопитель";
        return View("GEnericEdit", storage);
    }

    // Обновляет данные клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Storage storage, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != storage.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            storage, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(storage.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(storage.ProducerId);
            ViewBag.PageTitle = "Редактировать накопитель";
            return View("GenericEdit", storage);
        }

        try
        {
            _context.Update(storage);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Storage.Any(e => e.Id == storage.Id))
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

        var storage = await _context.Storage
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (storage is null) return NotFound();

        ViewBag.PageTitle = "Удалить накопитель";
        return View("GenericDelete", storage);
    }

    // Удаляет клавиатуру из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var storage = await _context.Storage.FindAsync(id);

        if (storage is not null)
        {
            _context.Storage.Remove(storage);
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
