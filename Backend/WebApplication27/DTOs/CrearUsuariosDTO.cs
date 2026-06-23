using System.ComponentModel.DataAnnotations;
namespace WebApplication27.DTOs
{
    public class CrearUsuariosDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede tener más de 50 caracteres")]
        public string apellido { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        public string email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(8, ErrorMessage = "La contraseña debe tener entre 8 caracteres")]
        public string password { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(21, ErrorMessage = "El DNI no puede tener más de 21 caracteres")]
        public string dni { get; set; }
    }
}
