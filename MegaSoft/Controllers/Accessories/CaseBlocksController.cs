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
public class CaseBlocksController : Controller
{
    private readonly MegaSoftContext _context;
    private readonly IFileService _fileService;

    public CaseBlocksController(MegaSoftContext context, IFileService fileService)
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
        var caseBlocks = await _context.CaseBlock
            .Include(c => c.Producer)
            .ToListAsync();

        ViewBag.PageTitle = "Корпуса";
        return View("GenericIndex", caseBlocks);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var caseBlock = await _context.CaseBlock
            .Include(c => c.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (caseBlock is null) return NotFound();

        ViewBag.PageTitle = "Подробнее о корпусе";
        return View("GenericDetails", caseBlock);
    }

    // =====================================================================
    // ---------------------------- CREATE ---------------------------------
    // =====================================================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        SetProducersDropdown();
        ViewBag.PageTitle = "Добавить корпус";
        return View("GenericCreate", new CaseBlock());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        CaseBlock caseBlock, IFormFile? ImagePath)
    {
        var (success, errorMessage) = await ImageUploader.ImageUploadAsync(caseBlock, ImagePath, null, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(caseBlock.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(caseBlock.ProducerId);
            ViewBag.PageTitle = "Добавить корпус";
            return View("GenericCreate", caseBlock);
        }

        _context.Add(caseBlock);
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

        var caseBlock = await _context.CaseBlock.FindAsync(id);
        if (caseBlock is null) return NotFound();

        SetProducersDropdown(caseBlock.ProducerId);
        ViewBag.PageTitle = "Редактирование корпуса";
        return View("GenericEdit", caseBlock);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Price,ImagePath,Quantity,ProducerId")]
        CaseBlock caseBlock, IFormFile? ImagePath, string ExistingImagePath)
    {
        if (id != caseBlock.Id) return NotFound();

        var (success, errorMessage) = await ImageUploader
            .ImageUploadAsync(caseBlock, ImagePath, ExistingImagePath, _fileService);

        if (!success)
            ModelState.AddModelError(nameof(caseBlock.ImagePath), errorMessage ?? string.Empty);

        if (!ModelState.IsValid)
        {
            SetProducersDropdown(caseBlock.ProducerId);
            ViewBag.PageTitle = "Редактирование корпуса";
            return View("GenericEdit", caseBlock);
        }

        try
        {
            _context.Update(caseBlock);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.CaseBlock.Any(e => e.Id == caseBlock.Id))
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

        var caseBlock = await _context.CaseBlock
            .Include(c => c.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (caseBlock is null) return NotFound();

        ViewBag.PageTitle = "Удаление корпуса";
        return View("GenericDelete", caseBlock);
    }

    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var caseBlock = await _context.CaseBlock.FindAsync(id);

        if (caseBlock != null)
        {
            _context.CaseBlock.Remove(caseBlock);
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
