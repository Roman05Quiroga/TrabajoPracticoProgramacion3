using System.ComponentModel.DataAnnotations;
namespace WebApplication27.DTOs
{
    public class CreaTransaccionDTO
    {
        [Required]
        public int UsuarioID { get; set; }

        [Required]
        [StringLength(10)]
        public string simbolo { get; set; }

        [Required]
        [RegularExpression("compra|venta", ErrorMessage = "El tipo de transacción debe ser 'compra' o 'venta'")]
        public string accion { get; set; }

        [Required]
        [Range(0.00000001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero")]
        public decimal cantidad { get; set; }

        public decimal precio { get; set; }

        public DateTime fechatransaccion { get; set; }
    }
}
