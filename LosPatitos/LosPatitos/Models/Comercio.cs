using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{

    public enum TipoIdentificacion
    {
        Fisica = 1,
        Juridica = 2
    }

    public enum TipoComercio
    {
        Restaurante = 1,
        Supermercado = 2,
        Ferreteria = 3,
        Otros = 4
    }

    public enum EstadoComercio
    {
        Actio = 1,
        Inactivo = 2
    }
    public class Comercio
    {
        [Key]
        public int IDComercio {  get; set; }
        public string Identificacion { get; set; }
        public TipoIdentificacion TipoIdentificacion { get; set; }
        public string Nombre { get; set; }

        public TipoComercio TipoComercio { get; set; }

        public string Direccion {  get; set; }  
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public EstadoComercio Estado { get; set; }
        public DateTime Registro { get; set; }
        public DateTime? Modificacion { get; set; }
    }
}
