using System.ComponentModel.DataAnnotations;
namespace WebApplication27.DTOs
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string email { get; set; }

        [Required]
        public string contrasenia { get; set; }
    }
}
