using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Insumo
    {
        public int Id { get; set; }

        [Display(Name="Tipo")]
        public string Tipo { get; set; } = ""; // Quimico / Goma roja / Goma azul / Goma amarilla

        [Display(Name="Descripcion")]
        public string? Descripcion { get; set; }

        [Display(Name="Cantidad")]
        public decimal Cantidad { get; set; }

        [Display(Name="Turno")]
        public string Turno { get; set; } = ""; // Turno mañana / tarde

        [Display(Name="Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Name="Operador")]
        public string Operador { get; set; } = "";
    }
}
