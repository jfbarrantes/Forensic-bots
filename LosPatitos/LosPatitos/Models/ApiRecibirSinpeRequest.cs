namespace LosPatitos.Models
{
    public class ApiRecibirSinpeRequest
    {
        public string TelefonoCaja {  get; set; }
        public string TelefonoOrigen {  get; set; }
        public string NombreOrigen { get; set; }
        public string TelefonoDestinatario { get; set; }
        public string NombreDestinatario { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }

    }
}
