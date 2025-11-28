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
public class GPUsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public GPUsController(MegaSoftContext context, IFileService fileService)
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
        var gpus = await _context.GPU
            .Include(k => k.Producer)
            .ToListAsync();

        return View("GenericIndex", gpus);
    }

    // Отображает подробную информацию о выбранной клавиатуре
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var gpu = await _context.GPU
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (gpu is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о видеокарте";
        return View("GenericDetails", gpu);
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
        ViewBag.PageTitle = "Добавить видеокарту";
        return View("GenericCreate", new GPU());
    }

    // Обрабатывает создание новой клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        GPU gpu,IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(gpu, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(gpu.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(gpu.ProducerId);
            ViewBag.PageTitle = "Добавить видеокарту";
            return View("GenericCreate", gpu);
        }

        _context.Add(gpu);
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

        var gpu = await _context.GPU.FindAsync(id);
        if (gpu is null) return NotFound();

        SetProducersDropdown(gpu.ProducerId);
        ViewBag.PageTitle = "Редактирование видеокарты";
        return View("GenericEdit", gpu);
    }

    // Обновляет данные клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        GPU gpu, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != gpu.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(gpu, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(gpu.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(gpu.ProducerId);
            ViewBag.PageTitle = "Редактирование видеокарты";
            return View("", gpu);
        }

        try
        {
            _context.Update(gpu);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.GPU.Any(e => e.Id == gpu.Id))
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

        var gpu = await _context.GPU
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (gpu is null) return NotFound();

        ViewBag.PageTitle = "Удаление видеокарты";
        return View("GenericDelete", gpu);
    }

    // Удаляет клавиатуру из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var gpu = await _context.GPU.FindAsync(id);

        if (gpu is not null)
        {
            _context.GPU.Remove(gpu);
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
