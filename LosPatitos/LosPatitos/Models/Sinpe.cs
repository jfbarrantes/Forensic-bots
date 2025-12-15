using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LosPatitos.Models
{
    public class Sinpe
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "El teléfono de origen es obligatorio")]
        [StringLength(10, MinimumLength = 8, ErrorMessage = "El teléfono de origen debe tener entre 8 y 10 dígitos")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono de origen debe contener solo números")]
        public string TelefonoOrigen { get; set; }

        [Required(ErrorMessage = "El nombre de origen es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre de origen no puede exceder 200 caracteres")]
        public string NombreOrigen { get; set; }

        [Required(ErrorMessage = "El teléfono de destino es obligatorio")]
        [StringLength(10, MinimumLength = 8, ErrorMessage = "El teléfono de destino debe tener entre 8 y 10 dígitos")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono de destino debe contener solo números")]
        [Column("TelefonoDestinatario")]
        public string? TelefonoDestino { get; set; }

        [Required(ErrorMessage = "El nombre del destinatario es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre del destinatario no puede exceder 200 caracteres")]
        public string? NombreDestinatario { get; set; }

        [Required(ErrorMessage = "El monto debe ser agregado")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? Descripcion { get; set; }

        [Column("Registro")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = false;

        [ForeignKey("Caja")]
        public int? IDCaja { get; set; }
        public Caja? Caja { get; set; }

        [Required]
        public int IDComercio { get; set; }
    }
}