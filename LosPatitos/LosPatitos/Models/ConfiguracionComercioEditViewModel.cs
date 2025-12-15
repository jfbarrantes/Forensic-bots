using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class ConfiguracionComercioEditViewModel
    {
        public int IDConfiguracion {  get; set; }

        [Required]
        public TipoConfiguracion? TipoConfiguracion { get; set; }
        [Required]
        [Range(0.01, 100)]
        public decimal Comision { get; set; }

        public EstadoConfiguracion Estado {  get; set; }
    }
}
