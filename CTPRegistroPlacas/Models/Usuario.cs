using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CTPRegistroPlacas.Models
{
    public class Usuario : IdentityUser
    {
        [Required]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Display(Name = "Departamento")]
        public string Departamento { get; set; } = "CTP";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}