using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    public class IncidenciasController : Controller
    {
        private readonly AppDbContext _db;
        public IncidenciasController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Incidencias.OrderByDescending(i => i.Fecha).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateIncidenciaPartial", new Incidencia());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Incidencia model)
        {
            if (ModelState.IsValid)
            {
                _db.Incidencias.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return PartialView("_CreateIncidenciaPartial", model);
        }
    }
}
