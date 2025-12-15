using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class UsuarioEditViewModel
    {
        public int IDUsuario { get; set; }
        [Required, StringLength(100)]
        public string Nombres { get; set; }
        [Required, StringLength(100)]
        public string PrimerApellido { get; set; }
        [Required, StringLength(100)]
        public string SegundoApellido { get; set; }
        [Required, StringLength(100)]
        public string Identificacion { get; set; }
        [Required, EmailAddress]
        public string Correo { get; set; }
        public bool Estado { get; set; }

    }
}
