using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class BitacoraEvento
    {
        [Key]
        public int ID { get; set; }
        public string? TablaEvento { get; set; }
        public string? TipoEvento { get; set; }
        public DateTime FechaEvento { get; set; } = DateTime.Now;
        public string? DescripcionEvento { get; set; }
        public string? StackTrace {  get; set; }
        public string? DatosAnteriores { get; set; }
        public string? DatosPosteriores { get; set; }
    }
}
