using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class UsuarioCrearViewModel
    {
        [Required]
        public int IDComercio { get; set; }
        [Required, StringLength(100)]
        public string Nombres { get; set; }
        [Required, StringLength(100)]
        public string PrimerApellido { get; set; }
        [Required, StringLength(100)]
        public string SegundoApellido { get; set; }
        [Required, StringLength(10)]
        public string Identificacion {  get; set; }

        [Required, EmailAddress]
        public string Correo {  get; set; }
        
    }
}
