using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers;

// Контроллер для управления клавиатурами
[Authorize]
public class CPUsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    // Внедрение зависимостей через конструктор
    public CPUsController(MegaSoftContext context, IFileService fileService)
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
        var cpus = await _context.CPUs
            .Include(k => k.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Процессоры";
        return View("GenericIndex", cpus);
    }

    // Отображает подробную информацию о выбранной клавиатуре
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var cpu = await _context.CPUs
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (cpu is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о процессоре";
        return View("GEnericDetails", cpu);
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
        ViewBag.PageTitle = "Добавить процессор";
        return View("GenericCreate", new CPU());
    }

    // Обрабатывает создание новой клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        CPU cpu, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            cpu, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(cpu.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(cpu.ProducerId);
            ViewBag.PageTitle = "Добавить процессор";
            return View("GenericCreate", cpu);
        }

        _context.Add(cpu);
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

        var cpu = await _context.CPUs.FindAsync(id);
        if (cpu is null) return NotFound();

        SetProducersDropdown(cpu.ProducerId);
        ViewBag.PageTitle = "Редактирование процессора";
        return View("GenericEdit", cpu);
    }

    // Обновляет данные клавиатуры
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        CPU cpu,IFormFile? ImagePath,string ExistingImagePath)
    {
        if (id != cpu.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(
            cpu, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(cpu.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(cpu.ProducerId);
            ViewBag.PageTitle = "Редактирование процессора";
            return View("GenericEdit", cpu);
        }

        try
        {
            _context.Update(cpu);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.CPUs.Any(e => e.Id == cpu.Id))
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

        var cpu = await _context.CPUs
            .Include(k => k.Producer)
            .FirstOrDefaultAsync(m => m.Id == id.Value);


        if (cpu is null) return NotFound();

        ViewBag.PageTitle = "Удаление процессора";
        return View("GenericDelete", cpu);
    }

    // Удаляет клавиатуру из базы данных
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cpu = await _context.CPUs.FindAsync(id);

        if (cpu is not null)
        {
            _context.CPUs.Remove(cpu);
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
