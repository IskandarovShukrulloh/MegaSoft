using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MegaSoft.Data;
using MegaSoft.Models;
using MegaSoft.Models.Computers;

namespace MegaSoft.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly MegaSoftContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CartController(MegaSoftContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =========================================================
        //                    Показ корзины
        // =========================================================
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            // если корзины нет — создаём
            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, Items = new List<CartItem>() };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return View(cart);
        }

        // =========================================================
        //                Добавление обычного товара
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, string name, decimal price)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Ищем или создаём корзину
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null)
            {
                cart = new Cart { UserId = user.Id };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync(); // ⚠ нужно сохранить, чтобы получить CartId
            }

            var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId && !i.IsCustomPc);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                var newItem = new CartItem
                {
                    ProductId = productId,
                    ProductName = name ?? "Неизвестный товар",
                    Price = price,
                    Quantity = 1,
                    CartId = cart.CartId // ⚠ вот ключевая строка
                };

                _context.CartItems.Add(newItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        //                Добавление сборки ПК (-10%)
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> AddFromBuild(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, Items = new List<CartItem>() };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var pc = await _context.PcBuilders.FirstOrDefaultAsync(p => p.Id == id);
            if (pc == null) return NotFound();

            // -10% скидка
            var discounted = pc.TotalPrice * 0.9m;

            cart.Items.Add(new CartItem
            {
                ProductId = pc.Id,
                ProductName = $"Сборка ПК #{pc.Id}",
                Price = discounted,
                Quantity = 1,
                IsCustomPc = true
            });

            await _context.SaveChangesAsync();

            TempData["Message"] = "🧩 Сборка добавлена в корзину со скидкой 10%!";
            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        //                Удаление
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        //                Очистка корзины
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.Items);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "🧾 Заказ оформлен, корзина очищена!";
            return RedirectToAction(nameof(Index));
        }
    }
}
