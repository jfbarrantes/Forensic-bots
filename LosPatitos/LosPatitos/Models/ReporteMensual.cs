using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LosPatitos.Models
{
    public class ReporteMensual
    {
        [Key]
        public int IDReporte { get; set; }

        [Required]
        public int IDComercio { get; set; }

        [ForeignKey(nameof(IDComercio))]
        public Comercio Comercio { get; set; }

        public int CantidadCajas { get; set; }

        public decimal TotalRecaudado { get; set; }
        public int CantidadSINPES { get; set; }
        public decimal TotalComision {  get; set; }
        public DateTime FechaReporte { get; set; }
        public int MesReporte { get; set; }
        public int AñoReporte { get; set; }

    }
}
