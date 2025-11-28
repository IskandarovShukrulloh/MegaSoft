using MegaSoft.Data;
using MegaSoft.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MegaSoft.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly MegaSoftContext _context;
        public ProductsController(MegaSoftContext context) => _context = context;
        public async Task<IActionResult> GetAll()
        {
            var model = new ProductCategoriesViewModel
            {
                CPUs = await _context.CPUs.Include(p => p.Producer).Take(3).ToListAsync(),
                GPUs = await _context.GPU.Include(p => p.Producer).Take(3).ToListAsync(),
                Mice = await _context.Mouse.Include(p => p.Producer).Take(3).ToListAsync(),
                Keyboards = await _context.Keyboard.Include(p => p.Producer).Take(3).ToListAsync(),
                Laptops = await _context.Laptop.Include(p => p.Producer).Take(2).ToListAsync(),
                //HomePcs = await _context.HomePc.Include(p => p.CPU).Include(p => p.GPU).Take(5).ToListAsync()
            };

            return View(model);
        }
    }
}
