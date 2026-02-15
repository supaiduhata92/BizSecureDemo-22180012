using BizSecureDemo22180012.Data;
using BizSecureDemo22180012.Models;
using BizSecureDemo22180012.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BizSecureDemo22180012.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderVm vm)
        {
            if (!ModelState.IsValid) return RedirectToAction("Index", "Home");

            var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            _db.Orders.Add(new Order
            {
                UserId = uid,
                Title = vm.Title,
                Amount = vm.Amount
            });

            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Details(int id) //not vulneruble
        {
            var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            // Обърнете внимание: търсим само по Id, без проверка за собственост
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == uid);
            if (order == null) return Forbid();
            return View(order);
        }
        //public async Task<IActionResult> Details(int id) //vulnerable
        //{
        //    // Обърнете внимание: търсим само по Id, без проверка за собственост
        //    var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        //    if (order == null) return NotFound();
        //    return View(order);
        //}

    }

}
