using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models;
using MegaSoft.Models.Computers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers.Other;

[Authorize]
public class LaptopsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public LaptopsController(MegaSoftContext context, IFileService fileService)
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
        var laptops = await _context.Laptop
            .Include(l => l.Producer)
            .ToListAsync();

        return View(laptops);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var laptop = await _context.Laptop
            .Include(l => l.Producer)
            .FirstOrDefaultAsync(l => l.Id == id.Value);

        if (laptop is null)
            return NotFound();

        return View(laptop);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Description,Price,ImagePath,Quantity,ProducerId")] Laptop laptop,
        IFormFile? ImagePath)
    {
        // ------------------ Загрузка изображения ------------------
        if (ImagePath is not null)
        {
            var (isSuccess, pathOrError) = _fileService.SaveImage(ImagePath);

            if (isSuccess == 1)
                laptop.ImagePath = $"/uploads/{pathOrError}";
            else
                ModelState.AddModelError(nameof(laptop.ImagePath), pathOrError);
        }

        // ------------------ Проверка модели ------------------
        if (!ModelState.IsValid)
        {
            LogErrors();
            SetProducersDropdown(laptop.ProducerId);
            return View(laptop);
        }

        // ------------------ Сохранение ------------------
        _context.Add(laptop);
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
        if (id is null)
            return NotFound();

        var laptop = await _context.Laptop.FindAsync(id);
        if (laptop is null)
            return NotFound();

        SetProducersDropdown(laptop.ProducerId);
        return View(laptop);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Description,Price,ImagePath,Quantity,ProducerId")] Laptop laptop,
        IFormFile? ImagePath,
        string ExistingImagePath)
    {
        if (id != laptop.Id)
            return NotFound();

        // ------------------ Обновление изображения ------------------
        if (ImagePath is not null)
        {
            var (isSuccess, pathOrError) = _fileService.SaveImage(ImagePath);

            if (isSuccess == 1)
            {
                if (!string.IsNullOrEmpty(ExistingImagePath))
                    _fileService.DeleteImage(ExistingImagePath);

                laptop.ImagePath = $"/uploads/{pathOrError}";
            }
            else
                ModelState.AddModelError(nameof(laptop.ImagePath), pathOrError);
        }
        else
        {
            laptop.ImagePath = ExistingImagePath;
        }

        // ------------------ Проверка модели ------------------
        if (!ModelState.IsValid)
        {
            LogErrors();
            SetProducersDropdown(laptop.ProducerId);
            return View(laptop);
        }

        // ------------------ Сохранение ------------------
        try
        {
            _context.Update(laptop);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Laptop.Any(e => e.Id == laptop.Id))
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
        if (id is null)
            return NotFound();

        var laptop = await _context.Laptop
            .Include(l => l.Producer)
            .FirstOrDefaultAsync(l => l.Id == id.Value);

        if (laptop is null)
            return NotFound();

        return View(laptop);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var laptop = await _context.Laptop.FindAsync(id);

        if (laptop is not null)
        {
            _context.Laptop.Remove(laptop);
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

    private void LogErrors()
    {
        var errors = string.Join(", ", ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage));

        Console.WriteLine($"❌ Ошибка модели (Laptops): {errors}");
    }

    private bool LaptopExists(int id) => _context.Laptop.Any(e => e.Id == id);
}
