using System.ComponentModel.DataAnnotations;

namespace LosPatitos.Models
{
    public class ApiLoginViewModel
    {
        [Required]
        public int IDComercio { get; set; }
    }
}
