using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Incidencia
    {
        public int Id { get; set; }

        [Display(Name="Orden")]
        public string? Orden { get; set; }

        [Display(Name="Operador")]
        public string Operador { get; set; } = "";

        [Display(Name="Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Name="Tipo")]
        public string Tipo { get; set; } = "";

        [Display(Name="Descripcion")]
        public string? Descripcion { get; set; }

        [Display(Name="Estado")]
        public string Estado { get; set; } = "Pendiente";
    }
}
