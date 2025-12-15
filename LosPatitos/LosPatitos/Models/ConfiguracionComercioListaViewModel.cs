namespace LosPatitos.Models
{
    public class ConfiguracionComercioListaViewModel
    {
        public int IDConfiguracion {  get; set; }
        public string Comercio { get; set; }
        public string TipoConfiguracion { get; set; }
        public decimal Comision { get; set; }
        public DateTime Registro { get; set; }
        public DateTime? Modificacion { get; set; }
        public string Estado { get; set; }
    }
}
