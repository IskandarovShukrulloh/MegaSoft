using MegaSoft.Data;
using MegaSoft.Models.Computers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers
{
    [Authorize]
    public class PcBuilderController : Controller
    {
        private readonly MegaSoftContext _context;

        public PcBuilderController(MegaSoftContext context)
        {
            _context = context;
        }

        // Показываем форму сборки
        [HttpGet]
        public IActionResult Build()
        {
            ViewBag.CPUs = new SelectList(_context.CPUs, "Id", "Name");
            ViewBag.Motherboards = new SelectList(_context.Motherboard, "Id", "Name");
            ViewBag.GPUs = new SelectList(_context.GPU, "Id", "Name");
            ViewBag.RAMs = new SelectList(_context.Storage, "Id", "Name");
            ViewBag.Storages = new SelectList(_context.Storage, "Id", "Name");
            ViewBag.CaseBlocks = new SelectList(_context.CaseBlock, "Id", "Name");
            ViewBag.Monitors = new SelectList(_context.Monitor, "Id", "Name");
            ViewBag.Keyboards = new SelectList(_context.Keyboard, "Id", "Name");
            ViewBag.Mice = new SelectList(_context.Mouse, "Id", "Name");
            ViewBag.Mousepads = new SelectList(_context.Mousepad, "Id", "Name");

            return View();
        }

        // Приём данных
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Build(PcBuilder pc)
        {
            if (!ModelState.IsValid)
            {
                return View(pc);
            }

            // рассчитываем цену сборки
            decimal total = 0;
            total += _context.CPUs.Find(pc.CPUId)?.Price ?? 0;
            total += _context.Motherboard.Find(pc.MotherboardId)?.Price ?? 0;
            total += _context.GPU.Find(pc.GPUId)?.Price ?? 0;
            total += _context.Storage.Find(pc.RAMId)?.Price ?? 0;
            total += _context.Storage.Find(pc.StorageId)?.Price ?? 0;
            total += _context.CaseBlock.Find(pc.CaseBlockId)?.Price ?? 0;
            total += _context.Monitor.Find(pc.MonitorId)?.Price ?? 0;
            total += _context.Keyboard.Find(pc.KeyboardId)?.Price ?? 0;
            total += _context.Mouse.Find(pc.MouseId)?.Price ?? 0;
            total += _context.Mousepad.Find(pc.MousepadId)?.Price ?? 0;

            // ✅ Сохранили сборку
            _context.PcBuilders.Add(pc);
            await _context.SaveChangesAsync();

            // ✅ Применяем скидку 10%
            pc.TotalPrice = pc.TotalPrice * 0.9m; // минус 10%
            await _context.SaveChangesAsync();

            // ✅ Добавляем в корзину (если у тебя CartController работает по Id и типу)
            return RedirectToAction("AddFromBuild", "Cart", new { id = pc.Id });

        }

        // Результат сборки
        [HttpGet]
        public async Task<IActionResult> Result(int id)
        {
            var pc = await _context.PcBuilders
                .Include(p => p.CPU)
                .Include(p => p.GPU)
                .Include(p => p.Motherboard)
                .Include(p => p.RAM)
                .Include(p => p.Storage)
                .Include(p => p.CaseBlock)
                .Include(p => p.Monitor)
                .Include(p => p.Keyboard)
                .Include(p => p.Mouse)
                .Include(p => p.Mousepad)
                .FirstOrDefaultAsync(p => p.Id == id);

            return View(pc);
        }
    }
}
