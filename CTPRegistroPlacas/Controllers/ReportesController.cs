using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CTPRegistroPlacas.Models;
using ClosedXML.Excel;

namespace CTPRegistroPlacas.Controllers
{
    [Authorize(Roles = "Gerente,Supervisor,Operador")]
    public class ReportesController : Controller
    {
        private readonly AppDbContext _db;
        public ReportesController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult ExportPlacas()
        {
            var placas = _db.Placas.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Placas");

                // Encabezados
                worksheet.Cell(1, 1).Value = "Fecha";
                worksheet.Cell(1, 2).Value = "Operador";
                worksheet.Cell(1, 3).Value = "Edición";
                worksheet.Cell(1, 4).Value = "N° OP";
                worksheet.Cell(1, 5).Value = "Cliente";
                worksheet.Cell(1, 6).Value = "Descripción";
                worksheet.Cell(1, 7).Value = "Motivo/Máquina";
                worksheet.Cell(1, 8).Value = "Tipo Placa";
                worksheet.Cell(1, 9).Value = "Reproceso";
                worksheet.Cell(1, 10).Value = "Solicitante";
                worksheet.Cell(1, 11).Value = "Razón";
                worksheet.Cell(1, 12).Value = "Cantidad";

                int fila = 2;
                foreach (var p in placas)
                {
                    worksheet.Cell(fila, 1).Value = p.Fecha.ToString("dd/MM/yyyy");
                    worksheet.Cell(fila, 2).Value = p.Operador;
                    worksheet.Cell(fila, 3).Value = p.Edicion;
                    worksheet.Cell(fila, 4).Value = p.Orden;
                    worksheet.Cell(fila, 5).Value = p.Cliente;
                    worksheet.Cell(fila, 6).Value = p.Descripcion;
                    worksheet.Cell(fila, 7).Value = p.Motivo;
                    worksheet.Cell(fila, 8).Value = p.TipoPlaca;
                    worksheet.Cell(fila, 9).Value = p.Reproceso ? "Sí" : "No";
                    worksheet.Cell(fila, 10).Value = p.Solicitante ?? "-";
                    worksheet.Cell(fila, 11).Value = p.Razon ?? "-";
                    worksheet.Cell(fila, 12).Value = p.Cantidad;
                    fila++;
                }

                worksheet.Columns().AdjustToContents();

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                stream.Position = 0;

                return File(stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Reporte_Placas_{DateTime.Now:yyyyMMddHHmm}.xlsx");
            }
        }
    }
}
