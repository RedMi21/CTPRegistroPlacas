using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    public class DensidadController : Controller
    {
        private readonly AppDbContext _db;
        public DensidadController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Densidades.OrderByDescending(d => d.Fecha).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateDensidadPartial", new Densidad());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Densidad model)
        {
            if (ModelState.IsValid)
            {
                _db.Densidades.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return PartialView("_CreateDensidadPartial", model);
        }
    }
}
