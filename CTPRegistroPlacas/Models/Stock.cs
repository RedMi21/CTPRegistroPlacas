using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Stock
    {
        public int Id { get; set; }

        [Display(Name="Material")]
        public string Material { get; set; } = ""; // enumerado: Quimico, Goma..., Trenol, Azura

        [Display(Name="CantidadActual")]
        public decimal CantidadActual { get; set; }

        [Display(Name="Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Name="Operador")]
        public string Operador { get; set; } = "";

        [Display(Name="StockMinimo")]
        public decimal StockMinimo { get; set; } = 0;
    }
}
