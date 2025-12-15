using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LosPatitos.Models
{
    public class Caja
    {
        [Key]
        public int? IDCaja { get; set; }

        [StringLength(200)]
        public string? Nombre { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }


        [StringLength(20)]
        public string? TelefonoSINPE { get; set; }

        public DateTime? Registro { get; set; }

        public bool? Estado { get; set; }

        public int IDComercio { get; set; }

        public DateTime? Modificacion { get; set; }

        [ForeignKey("IDComercio")]
        public Comercio? Comercio { get; set; }
    }
}
