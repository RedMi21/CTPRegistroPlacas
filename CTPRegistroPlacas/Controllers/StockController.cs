using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    public class StockController : Controller
    {
        private readonly AppDbContext _db;
        public StockController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Stocks.OrderByDescending(s => s.Fecha).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateStockPartial", new Stock());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Stock model)
        {
            if (ModelState.IsValid)
            {
                _db.Stocks.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return PartialView("_CreateStockPartial", model);
        }
    }
}
