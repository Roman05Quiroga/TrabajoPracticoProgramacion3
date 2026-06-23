using System.ComponentModel.DataAnnotations;

namespace WebApplication27.Models
{
    public class Cripto
    {
        public int Id { get; set; }
        [Required]
        public string nombre { get; set; }
        [Required]
        public string simbolo { get; set; }

    }
}
