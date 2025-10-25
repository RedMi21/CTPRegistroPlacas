using Microsoft.AspNetCore.Mvc;
using CTPRegistroPlacas.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Controllers
{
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

            return View();
        }
    }
}
