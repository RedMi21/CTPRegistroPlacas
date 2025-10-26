using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CTPRegistroPlacas.Models;
using ClosedXML.Excel;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class ImportController : Controller
    {
        private readonly AppDbContext _db;
        public ImportController(AppDbContext db) { _db = db; }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile excelFile)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                ViewBag.Error = "Seleccione un archivo Excel válido.";
                return View("Index");
            }

            try
            {
                using var stream = new MemoryStream();
                await excelFile.CopyToAsync(stream);
                using var workbook = new XLWorkbook(stream);
                var sheet = workbook.Worksheet(1);

                int row = 2;
                while (!sheet.Cell(row, 1).IsEmpty())
                {
                    var placa = new Placa
                    {
                        Operador = sheet.Cell(row, 1).GetValue<string>(),
                        Fecha = sheet.Cell(row, 2).GetDateTime(),
                        Edicion = sheet.Cell(row, 3).GetValue<string>(),
                        Orden = sheet.Cell(row, 4).GetValue<string>(),
                        Cliente = sheet.Cell(row, 5).GetValue<string>(),
                        Descripcion = sheet.Cell(row, 6).GetValue<string>(),
                        Motivo = sheet.Cell(row, 7).GetValue<string>(),
                        TipoPlaca = "Trenol",
                        Cantidad = 1
                    };
                    _db.Placas.Add(placa);
                    row++;
                }
                await _db.SaveChangesAsync();
                ViewBag.Mensaje = "Datos importados correctamente.";
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al procesar el archivo: " + ex.Message;
            }

            return View("Index");
        }
    }
}
