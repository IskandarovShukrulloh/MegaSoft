using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MegaSoft.Data;
using MegaSoft.Models;

namespace MegaSoft.Controllers
{
    public class SearchController : Controller
    {
        private readonly MegaSoftContext _context;

        public SearchController(MegaSoftContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return View(new SearchResultViewModel());

            query = query.ToLower();

            var results = new SearchResultViewModel
            {
                Query = query,

                GPUs = await _context.GPU
                    .Where(g => g.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                CPUs = await _context.CPUs
                    .Where(c => c.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Mice = await _context.Mouse
                    .Where(m => m.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Other = await _context.Other
                    .Where(o => o.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Laptops = await _context.Laptop
                    .Where(l => l.Name.ToLower().Contains(query))
                    .ToListAsync(),

                Monitors = await _context.Monitor
                    .Where(m => m.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Storages = await _context.Storage
                    .Where(s => s.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Mousepads = await _context.Mousepad
                    .Where(mp => mp.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Keyboards = await _context.Keyboard
                    .Where(k => k.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                CaseBlocks = await _context.CaseBlock
                    .Where(cb => cb.Name!.ToLower().Contains(query))
                    .ToListAsync(),

                Motherboards = await _context.Motherboard
                    .Where(mb => mb.Name!.ToLower().Contains(query))
                    .ToListAsync()
            };

            return View(results);
        }
    }
}
