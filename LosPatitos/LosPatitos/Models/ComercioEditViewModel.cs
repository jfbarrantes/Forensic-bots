using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class ComercioEditViewModel
    {
        public int IDComercio {  get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [Required]
        public TipoComercio tipoComercio { get; set; }

        [Required]
        [StringLength(20)]
        public string Telefono { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Correo { get; set; }

        [Required]
        [StringLength(500)]
        public string Direccion { get; set; }

        public bool Estado { get; set; }

        public DateTime Modificacion { get; set; }

        public string Identificacion { get; set; }

    }
}
