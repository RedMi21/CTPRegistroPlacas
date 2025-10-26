using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class DensidadController : Controller
    {
        private readonly AppDbContext _db;
        public DensidadController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Densidades.OrderByDescending(d => d.Fecha).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateDensidadPartial", new Densidad());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Orden,Operador,Fecha,Maquina,Punto25_Izq,Punto25_Der,Punto50_Izq,Punto50_Der,Punto75_Izq,Punto75_Der,Observaciones")] Densidad model)
        {
            if (ModelState.IsValid)
            {
                _db.Densidades.Add(model);
                await _db.SaveChangesAsync();
                return Json(new { success = true, message = "Checklist de densidad registrado correctamente" });
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateDensidadPartial", model);
        }
    }
}