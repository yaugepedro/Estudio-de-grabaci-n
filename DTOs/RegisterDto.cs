using System.ComponentModel.DataAnnotations;
using EstudioGrabacionCRUD.Models;

namespace EstudioGrabacionCRUD.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public RolUsuario Rol { get; set; } = RolUsuario.Recepcionista;
    }
}