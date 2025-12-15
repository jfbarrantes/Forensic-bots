using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LosPatitos.Models
{
    public class Usuario
    {
        [Key]
        public int IDUsuario { get; set; }

        [Required]
        public int IDComercio { get; set; }

        public Guid? IDNetUser { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; }
        [Required, StringLength(100)]
        public string PrimerApellido { get; set; }
        [Required, StringLength(100)]
        public string SegundoApellido { get; set; }
        [Required, StringLength(10)]
        public string Identificacion {  get; set; }
        [Required, EmailAddress, StringLength(200)]
        public string Correo {  get; set; }
        public DateTime Registro { get; set; } = DateTime.Now;
        public DateTime? Modificacion { get; set; }

        public bool Estado { get; set; } = true;
        [ForeignKey(nameof(IDComercio))]
        public Comercio Comercio { get; set; }

    }
}
