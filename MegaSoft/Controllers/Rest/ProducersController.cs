using MegaSoft.Data;
using MegaSoft.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers.Other;

[Authorize(Roles = "Admin")]
public class ProducersController : Controller
{
    private readonly MegaSoftContext _context;
    public ProducersController(MegaSoftContext context) => _context = context;

    // =======================================================================
    //                  🟢 Список производителей
    // =======================================================================
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var producers = await _context.Producers.ToListAsync();
        return View(producers);
    }

    // =======================================================================
    //                  🔍 Детали
    // =======================================================================
    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var producer = await _context.Producers
            .FirstOrDefaultAsync(p => p.ProducerId == id.Value);

        return producer is null ? NotFound() : View(producer);
    }

    // =======================================================================
    // ➕ Создание
    // =======================================================================
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProducerId,ProducerName")] Producer producer)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors)
                                                            .Select(e => e.ErrorMessage));
            Console.WriteLine($"❌ Ошибка модели (Producer): {errors}");
            return View(producer);
        }

        _context.Add(producer);
        await _context.SaveChangesAsync();

        Console.WriteLine($"✅ Добавлен производитель: {producer.ProducerName}");
        return RedirectToAction(nameof(Index));
    }

    // =======================================================================
    // ✏️ Редактирование
    // =======================================================================
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var producer = await _context.Producers.FindAsync(id);
        return producer is null ? NotFound() : View(producer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProducerId,ProducerName")] Producer producer)
    {
        if (id != producer.ProducerId) return NotFound();

        if (!ModelState.IsValid)
        {
            var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors)
                                                            .Select(e => e.ErrorMessage));
            Console.WriteLine($"❌ Ошибка модели при редактировании: {errors}");
            return View(producer);
        }

        try
        {
            _context.Update(producer);
            await _context.SaveChangesAsync();
            Console.WriteLine($"✏️ Изменён производитель: {producer.ProducerName}");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProducerExists(producer.ProducerId))
                return NotFound();
            else
                throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // =======================================================================
    //                      ❌ Удаление
    // =======================================================================
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var producer = await _context.Producers
            .FirstOrDefaultAsync(p => p.ProducerId == id.Value);

        return producer is null ? NotFound() : View(producer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producer = await _context.Producers.FindAsync(id);

        if (producer is not null)
        {
            _context.Producers.Remove(producer);
            await _context.SaveChangesAsync();
            Console.WriteLine($"🗑 Удалён производитель: {producer.ProducerName}");
        }

        return RedirectToAction(nameof(Index));
    }

    // =======================================================================
    private bool ProducerExists(int id) =>
        _context.Producers.Any(p => p.ProducerId == id);
}
