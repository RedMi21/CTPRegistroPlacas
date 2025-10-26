using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CTPRegistroPlacas.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["OperadoresList"] = await _db.Operadores.Select(o => o.Nombre).ToListAsync();
            ViewBag.PlacasRecientes = await _db.Placas.OrderByDescending(p => p.Id).Take(10).ToListAsync();
            
            // Agregar estadísticas para el dashboard
            ViewBag.TotalPlacas = await _db.Placas.CountAsync();
            ViewBag.TotalIncidencias = await _db.Incidencias.CountAsync();
            ViewBag.TotalInsumos = await _db.Insumos.CountAsync();
            ViewBag.StockAlert = await _db.Stocks.CountAsync(s => s.CantidadActual <= s.StockMinimo);

            return View();
        }
    }
}