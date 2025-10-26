using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class StockController : Controller
    {
        private readonly AppDbContext _db;
        public StockController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Stocks.OrderByDescending(s => s.Fecha).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateStockPartial", new Stock());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Material,CantidadActual,StockMinimo,Operador")] Stock model)
        {
            if (ModelState.IsValid)
            {
                _db.Stocks.Add(model);
                await _db.SaveChangesAsync();
                return Json(new { success = true, message = "Stock actualizado correctamente" });
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateStockPartial", model);
        }

        // EDITAR STOCK
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var stock = await _db.Stocks.FindAsync(id);
            if (stock == null)
                return NotFound();

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditStockPartial", stock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Material,CantidadActual,StockMinimo,Operador")] Stock stock)
        {
            if (id != stock.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(stock);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, message = "Stock actualizado correctamente" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockExists(stock.Id))
                        return NotFound();
                    else
                        throw;
                }
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditStockPartial", stock);
        }

        private bool StockExists(int id)
        {
            return _db.Stocks.Any(e => e.Id == id);
        }

        // ELIMINAR STOCK
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var stock = await _db.Stocks.FindAsync(id);
            if (stock == null)
                return NotFound();

            return PartialView("_DeleteStockPartial", stock);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stock = await _db.Stocks.FindAsync(id);
            if (stock == null)
                return NotFound();

            _db.Stocks.Remove(stock);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Registro de stock eliminado correctamente" });
        }
    }
}