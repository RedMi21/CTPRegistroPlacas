using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Placa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Número de OP")]
        public string Orden { get; set; } = string.Empty;

        [Required]
        public string Operador { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public string Edicion { get; set; } = string.Empty;

        [Required]
        public string Cliente { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Descripción de la OTI")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Motivo / Máquina")]
        public string Motivo { get; set; } = string.Empty; // Ej: "KBA1" o "KBA2"

        [Display(Name = "Es Reproceso")]
        public bool Reproceso { get; set; } = false;

        [Display(Name = "Razón del Reproceso")]
        public string? Razon { get; set; }

        [Display(Name = "Solicitante")]
        public string? Solicitante { get; set; }

        [Required]
        [Display(Name = "Tipo de Placa")]
        public string TipoPlaca { get; set; } = string.Empty; // Ej: Trenol o Azura

        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; } = 1;
    }
}
