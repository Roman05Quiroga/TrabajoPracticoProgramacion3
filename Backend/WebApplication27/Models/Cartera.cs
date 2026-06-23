using System.ComponentModel.DataAnnotations;

namespace WebApplication27.Models
{
    public class Cartera
    {
        public int Id { get; set; }
        public int UsuarioID { get; set; }
        public int CriptoID { get; set; }
        [Required]
        public decimal cantidad { get; set; }
    }
}
