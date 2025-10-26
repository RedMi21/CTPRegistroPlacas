using CTPRegistroPlacas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class PlacasController : Controller
    {
        private readonly AppDbContext _db;

        public PlacasController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> List()
        {
            var placas = await _db.Placas
                .OrderByDescending(p => p.Fecha)
                .ThenByDescending(p => p.Id)
                .ToListAsync();
            return View(placas);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditPlacaPartial", placa);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Orden,Operador,Fecha,Edicion,Cliente,Descripcion,Motivo,Reproceso,Razon,Solicitante,TipoPlaca,Cantidad")] Placa placa)
        {
            if (id != placa.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(placa);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, message = "Registro actualizado correctamente" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlacaExists(placa.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditPlacaPartial", placa);
        }

        private bool PlacaExists(int id)
        {
            return _db.Placas.Any(e => e.Id == id);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            return PartialView("_DeletePlacaPartial", placa);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var placa = await _db.Placas.FindAsync(id);
            if (placa == null)
                return NotFound();

            _db.Placas.Remove(placa);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Registro eliminado correctamente" });
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreatePlacaPartial", new Placa());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Orden,Operador,Fecha,Edicion,Cliente,Descripcion,Motivo,Reproceso,Razon,Solicitante,TipoPlaca,Cantidad")] Placa placa)
        {
            if (ModelState.IsValid)
            {
                _db.Placas.Add(placa);
                await _db.SaveChangesAsync();
                return Json(new { success = true, message = "Placa registrada correctamente" });
            }

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreatePlacaPartial", placa);
        }
    }
}
