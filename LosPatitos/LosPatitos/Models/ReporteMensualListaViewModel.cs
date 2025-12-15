namespace LosPatitos.Models
{
    public class ReporteMensualListaViewModel
    {
        public string Comercio { get; set; }
        public int CantidadCajas { get; set; }
        public decimal TotalRecaudado { get; set; }
        public int CantidadSINPES { get; set; }
        public decimal TotalComision {  get; set; }
        public DateTime FechaReporte { get; set; }
    }
}
