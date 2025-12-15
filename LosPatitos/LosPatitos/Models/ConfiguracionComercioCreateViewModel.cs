using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class ConfiguracionComercioCreateViewModel
    {
        [Required]
        [Display(Name = "Comercio")]
        public int IDComercio {  get; set; }

        [Required]
        [Display(Name = "Tipo de la configuración")]
        public TipoConfiguracion TipoConfiguracion { get; set; }

        [Required]
        [Range(1, 100)]
        public int Comision { get; set; }
    }
}
