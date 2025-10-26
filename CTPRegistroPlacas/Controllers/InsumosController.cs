using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class InsumosController : Controller
    {
        private readonly AppDbContext _db;
        public InsumosController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> List()
        {
            var list = await _db.Insumos.OrderByDescending(i => i.Fecha).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateInsumoPartial", new Insumo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Tipo,Descripcion,Cantidad,Turno,Operador")] Insumo model)
        {
            if (ModelState.IsValid)
            {
                _db.Insumos.Add(model);
                await _db.SaveChangesAsync();
                return Json(new { success = true, message = "Insumo registrado correctamente" });
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_CreateInsumoPartial", model);
        }

        // EDITAR INSUMO
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var insumo = await _db.Insumos.FindAsync(id);
            if (insumo == null)
                return NotFound();

            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditInsumoPartial", insumo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Tipo,Descripcion,Cantidad,Turno,Operador")] Insumo insumo)
        {
            if (id != insumo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(insumo);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, message = "Insumo actualizado correctamente" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InsumoExists(insumo.Id))
                        return NotFound();
                    else
                        throw;
                }
            }
            
            ViewData["OperadoresList"] = await _db.Operadores.ToListAsync();
            return PartialView("_EditInsumoPartial", insumo);
        }

        private bool InsumoExists(int id)
        {
            return _db.Insumos.Any(e => e.Id == id);
        }

        // ELIMINAR INSUMO
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var insumo = await _db.Insumos.FindAsync(id);
            if (insumo == null)
                return NotFound();

            return PartialView("_DeleteInsumoPartial", insumo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var insumo = await _db.Insumos.FindAsync(id);
            if (insumo == null)
                return NotFound();

            _db.Insumos.Remove(insumo);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Insumo eliminado correctamente" });
        }
    }
}