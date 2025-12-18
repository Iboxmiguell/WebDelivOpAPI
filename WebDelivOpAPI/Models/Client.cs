using System.ComponentModel.DataAnnotations;

namespace WebDelivOpAPI.Models
{
    public class Client
    {
        [Key]
        public int IdCliente { get; set; }

        [Required]
        public string NombreCliente { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{1,2}\.\d{3}\.\d{3}-[\dkK]$",
        ErrorMessage = "La cédula debe tener el formato XX.XXX.XXX-X")]
        public string RutCliente { get; set; } = string.Empty;
    }
}
