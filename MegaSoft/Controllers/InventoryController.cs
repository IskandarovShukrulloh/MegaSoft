using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Определение пространства имен для контроллеров
namespace MegaSoft.Controllers;


[Authorize] 
public class InventoryController : Controller
{

    [Authorize(Roles = "Admin")]
    public IActionResult GetAll() => View();

    [Authorize(Roles = "User")]
    public IActionResult Details(int id) => View();
}