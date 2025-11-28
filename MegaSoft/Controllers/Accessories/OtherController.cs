using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers;

// Контроллер для управления прочими товарами
[Authorize]
public class OtherController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public OtherController(MegaSoftContext context, IFileService fileService)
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
        var others = await _context.Other
            .Include(k => k.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Прочие товары";
        return View("GenericIndex", others);
    }

    // Отображает подробную информацию о выбранной клавиатуре
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var other = await _context.Other
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (other is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о прочем товаре";
        return View("GenericDetails", other);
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
        ViewBag.PageTitle = "Добавить прочий товар";
        return View("GenericCreate", new Others());
    }

    // Обрабатывает создание новой клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Others other, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(other, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(other.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(other.ProducerId);
            ViewBag.PageTitle = "Добавить прочий товар";
            return View("GenericCreate", other);
        }

        _context.Add(other);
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

        var other = await _context.Other.FindAsync(id);
        if (other is null) return NotFound();

        SetProducersDropdown(other.ProducerId);
        ViewBag.PageTitle = "Редактирование прочего товара";
        return View("GenericEdit", other);
    }

    // Обновляет данные клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        Others other,IFormFile? ImagePath,string ExistingImagePath)
    {
        if (id != other.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(other, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(other.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(other.ProducerId);
            ViewBag.PageTitle = "Редактирование прочего товара";
            return View("GenericEdit", other);
        }

        try
        {
            _context.Update(other);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Other.Any(e => e.Id == other.Id))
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

        var other = await _context.Other
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (other is null) return NotFound();
        
        ViewBag.PageTitle = "Удаление товара";
        return View("GenericDelete", other);
    }

    // Удаляет клавиатуру из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var other = await _context.Other.FindAsync(id);

        if (other is not null)
        {
            _context.Other.Remove(other);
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
