using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LosPatitos.Models
{

    public enum TipoConfiguracion
    {
        Plataforma = 1,
        Externa = 2,
        Ambos = 3
    }

    public enum EstadoConfiguracion
    {
        Activo = 1,
        Inactivo = 2
    }

    public class ConfiguracionComercio
    {
        [Key]
        public int IDConfiguracion { get; set; }

        [Required]
        public int IDComercio { get; set; }

        [ForeignKey(nameof(IDComercio))]
        public Comercio Comercio { get; set; }

        [Required]
        public TipoConfiguracion? TipoConfiguracion { get; set; }

        [Required]
        public decimal Comision {  get; set; }

        public DateTime Registro {  get; set; }
        public DateTime? Modificacion { get; set; }
        [Column("EstadoConfiguracion")]
        public EstadoConfiguracion Estado { get; set; }
    }
}
