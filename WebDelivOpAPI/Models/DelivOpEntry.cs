using System.ComponentModel.DataAnnotations;

namespace WebDelivOpAPI.Models
{
    public class DelivOpEntry
    {
        [Key]
        public int IdPedido { get; set; }
        [Required(ErrorMessage = "Por favor ingrese una Fecha")]
        public DateTime FechaPedido { get; set; } = DateTime.Now;
        [Required]
        public int IdCliente { get; set; }
        [Required(ErrorMessage = "Por favor ingrese el Nombre del Cliente/Empresa")]
        //[StringLength(60,MinimumLength = 3, ErrorMessage = "El Nombre debe ser entre 3 a 60 Caracteres!")]
        public string NombreCliente { get; set; } = String.Empty;
        [Required(ErrorMessage = "Por favor ingrese el Rut del Cliente")]
        [RegularExpression(@"^\d{1,2}\.\d{3}\.\d{3}-[\dkK]$",
        ErrorMessage = "La cédula debe tener el formato XX.XXX.XXX-X")]
        public string RutCliente { get; set; } = String.Empty;
    }
}
