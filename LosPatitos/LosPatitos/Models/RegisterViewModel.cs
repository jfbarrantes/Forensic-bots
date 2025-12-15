using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        [StringLength(200)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string? Rol { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombres { get; set; }

        [StringLength(100)]
        public string? PrimerApellido { get; set; }

        [StringLength(100)]
        public string? SegundoApellido { get; set; }

        [StringLength(10)]
        public string? Identificacion { get; set; }

        [Required(ErrorMessage = "El comercio es obligatorio")]
        public int IDComercio { get; set; }
    }
}
