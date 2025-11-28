using MegaSoft.Data;
using MegaSoft.Data.Services;
using MegaSoft.Models.Computers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers.Other;

[Authorize]
public class HomePcsController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public HomePcsController(MegaSoftContext context, IFileService fileService)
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
        var homePcs = await _context.HomePc
            .Include(p => p.Keyboard)
            .Include(p => p.Mouse)
            .Include(p => p.Mousepad)
            .Include(p => p.Monitor)
            .Include(p => p.CPU)
            .Include(p => p.GPU)
            .Include(p => p.CaseBlock)
            .Include(p => p.Motherboard)
            .ToListAsync();

        return View(homePcs);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var homePc = await _context.HomePc
            .Include(p => p.Keyboard)
            .Include(p => p.Mouse)
            .Include(p => p.Mousepad)
            .Include(p => p.Monitor)
            .Include(p => p.CPU)
            .Include(p => p.GPU)
            .Include(p => p.CaseBlock)
            .Include(p => p.Motherboard)
            .FirstOrDefaultAsync(p => p.PcId == id.Value);

        return homePc is null ? NotFound() : View(homePc);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetDropdowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("PcId,Price,ImagePath,PcStorage,KeyboardId,MouseId,MousepadId,MonitorId,CPUID,GPUID,CaseBlockId,MotherboardId")]
        HomePc homePc,
        IFormFile? ImagePath)
    {
        // ---------- Обработка изображения ----------
        if (ImagePath is not null)
        {
            var (isSuccess, pathOrError) = _fileService.SaveImage(ImagePath);

            if (isSuccess == 1)
                homePc.ImagePath = $"/uploads/{pathOrError}";
            else
                ModelState.AddModelError(nameof(homePc.ImagePath), pathOrError);
        }

        // ---------- Проверка модели ----------
        if (!ModelState.IsValid)
        {
            LogErrors();
            SetDropdowns(homePc);
            return View(homePc);
        }

        _context.Add(homePc);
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

        var homePc = await _context.HomePc.FindAsync(id);
        if (homePc is null)
            return NotFound();

        SetDropdowns(homePc);
        return View(homePc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("PcId,Price,ImagePath,PcStorage,KeyboardId,MouseId,MousepadId,MonitorId,CPUID,GPUID,CaseBlockId,MotherboardId")]
        HomePc homePc,
        IFormFile? ImagePath,
        string ExistingImagePath)
    {
        if (id != homePc.PcId)
            return NotFound();

        // ---------- Обновление изображения ----------
        if (ImagePath is not null)
        {
            var (isSuccess, pathOrError) = _fileService.SaveImage(ImagePath);

            if (isSuccess == 1)
            {
                if (!string.IsNullOrEmpty(ExistingImagePath))
                    _fileService.DeleteImage(ExistingImagePath);

                homePc.ImagePath = $"/uploads/{pathOrError}";
            }
            else
                ModelState.AddModelError(nameof(homePc.ImagePath), pathOrError);
        }
        else
        {
            homePc.ImagePath = ExistingImagePath;
        }

        // ---------- Проверка модели ----------
        if (!ModelState.IsValid)
        {
            LogErrors();
            SetDropdowns(homePc);
            return View(homePc);
        }

        try
        {
            _context.Update(homePc);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.HomePc.Any(e => e.PcId == homePc.PcId))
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

        var homePc = await _context.HomePc
            .Include(p => p.Keyboard)
            .Include(p => p.Mouse)
            .Include(p => p.Mousepad)
            .Include(p => p.Monitor)
            .Include(p => p.CPU)
            .Include(p => p.GPU)
            .Include(p => p.CaseBlock)
            .Include(p => p.Motherboard)
            .FirstOrDefaultAsync(p => p.PcId == id.Value);

        return homePc is null ? NotFound() : View(homePc);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var homePc = await _context.HomePc.FindAsync(id);

        if (homePc is not null)
        {
            _context.HomePc.Remove(homePc);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // ------------------------- ВСПОМОГАТЕЛЬНЫЕ ---------------------------
    // =====================================================================

    private void SetDropdowns(HomePc? homePc = null)
    {
        ViewData["KeyboardId"] = new SelectList(_context.Keyboard, "Id", "Name", homePc?.KeyboardId);
        ViewData["MouseId"] = new SelectList(_context.Mouse, "Id", "Name", homePc?.MouseId);
        ViewData["MousepadId"] = new SelectList(_context.Mousepad, "Id", "Name", homePc?.MousepadId);
        ViewData["MonitorId"] = new SelectList(_context.Monitor, "Id", "Name", homePc?.MonitorId);
        ViewData["CPUID"] = new SelectList(_context.CPUs, "Id", "Name", homePc?.CPUID);
        ViewData["GPUID"] = new SelectList(_context.GPU, "Id", "Name", homePc?.GPUID);
        ViewData["CaseBlockId"] = new SelectList(_context.CaseBlock, "Id", "Name", homePc?.CaseBlockId);
        ViewData["MotherboardId"] = new SelectList(_context.Motherboard, "Id", "Name", homePc?.MotherboardId);
    }

    private void LogErrors()
    {
        var errors = string.Join(", ", ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage));
        Console.WriteLine($"❌ Ошибка модели (HomePC): {errors}");
    }

    private bool HomePcExists(int id) => _context.HomePc.Any(e => e.PcId == id);
}
