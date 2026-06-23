using System.ComponentModel.DataAnnotations;

namespace WebApplication27.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        [Required] // El atributo [Required] indica que el campo es obligatorio
        [StringLength(50)]
        public string nombre { get; set; }
        [Required]
        [StringLength(50)]
        public string apellido { get; set; }
        [Required]
        [EmailAddress]
        public string email { get; set; }
        public string password { get; set; }
        [Required]
        [StringLength(21)]
        public string dni { get; set; }
        public DateTime fechaRegistro { get; set; } = DateTime.Now;
    }
}
