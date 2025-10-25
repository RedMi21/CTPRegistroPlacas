using CTPRegistroPlacas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    public class PlacasController : Controller
    {
        private readonly AppDbContext _db;

        public PlacasController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> List()
        {
            var placas = await _db.Placas.ToListAsync();
            return View(placas);
        }
        // GET: Editar Placa
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditPlacaPartial", placa); // ✅ debe ser PartialView
        }
        // POST: Editar Placa
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Placa placa)
        {
            if (id != placa.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return PartialView("_EditPlacaPartial", placa);

            _db.Update(placa);
            await _db.SaveChangesAsync();

            // ✅ Si se guarda correctamente, devolvemos un pequeño resultado para AJAX
            return Json(new { success = true });
        }


        // GET: Confirmar Eliminación
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            return PartialView("_DeletePlacaPartial", placa); // ✅ igual aquí
        }

        // POST: Eliminar Placa
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            _db.Placas.Remove(placa);
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> Create(Placa placa)
        {
            if (!ModelState.IsValid)
                return PartialView("_CreatePlacaPartial", placa);

            _db.Placas.Add(placa);
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
