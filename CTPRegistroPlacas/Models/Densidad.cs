using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Densidad
    {
        public int Id { get; set; }

        [Display(Name="Orden")]
        public string? Orden { get; set; }

        [Display(Name="Operador")]
        public string Operador { get; set; } = "";

        [Display(Name="Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Name="Máquina")]
        public string Maquina { get; set; } = ""; // KBA1/KBA2

        // Izquierda / Derecha para 25
        [Range(24.5, 25.5)]
        public decimal Punto25_Izq { get; set; }

        [Range(24.5, 25.5)]
        public decimal Punto25_Der { get; set; }

        // 50
        [Range(49.5, 50.5)]
        public decimal Punto50_Izq { get; set; }

        [Range(49.5, 50.5)]
        public decimal Punto50_Der { get; set; }

        // 75
        [Range(74.5, 75.5)]
        public decimal Punto75_Izq { get; set; }

        [Range(74.5, 75.5)]
        public decimal Punto75_Der { get; set; }

        public string? Observaciones { get; set; }
    }
}
