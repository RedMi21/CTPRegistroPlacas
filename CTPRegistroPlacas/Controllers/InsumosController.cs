using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    public class InsumosController : Controller
    {
        private readonly AppDbContext _db;
        public InsumosController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Insumos.OrderByDescending(i => i.Fecha).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateInsumoPartial", new Insumo());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Insumo model)
        {
            if (ModelState.IsValid)
            {
                _db.Insumos.Add(model);

                // Update stock when insumo is a Entrada (si decides manejar entradas por Insumo)
                var stock = _db.Stocks.FirstOrDefault(s => s.Material == model.Descripcion);
                if (stock != null) stock.CantidadActual += model.Cantidad;

                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return PartialView("_CreateInsumoPartial", model);
        }
    }
}
