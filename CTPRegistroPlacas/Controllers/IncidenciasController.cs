using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class IncidenciasController : Controller
    {
        private readonly AppDbContext _db;
        public IncidenciasController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Incidencias.OrderByDescending(i => i.Fecha).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateIncidenciaPartial", new Incidencia());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Orden,Operador,Fecha,Tipo,Descripcion,Estado")] Incidencia model)
        {
            if (ModelState.IsValid)
            {
                _db.Incidencias.Add(model);
                await _db.SaveChangesAsync();
                return Json(new { success = true, message = "Incidencia reportada correctamente" });
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateIncidenciaPartial", model);
        }

        // EDITAR INCIDENCIA
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var incidencia = await _db.Incidencias.FindAsync(id);
            if (incidencia == null)
                return NotFound();

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditIncidenciaPartial", incidencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Orden,Operador,Fecha,Tipo,Descripcion,Estado")] Incidencia incidencia)
        {
            if (id != incidencia.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(incidencia);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, message = "Incidencia actualizada correctamente" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IncidenciaExists(incidencia.Id))
                        return NotFound();
                    else
                        throw;
                }
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditIncidenciaPartial", incidencia);
        }

        private bool IncidenciaExists(int id)
        {
            return _db.Incidencias.Any(e => e.Id == id);
        }

        // ELIMINAR INCIDENCIA
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var incidencia = await _db.Incidencias.FindAsync(id);
            if (incidencia == null)
                return NotFound();

            return PartialView("_DeleteIncidenciaPartial", incidencia);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var incidencia = await _db.Incidencias.FindAsync(id);
            if (incidencia == null)
                return NotFound();

            _db.Incidencias.Remove(incidencia);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Incidencia eliminada correctamente" });
        }
    }
}