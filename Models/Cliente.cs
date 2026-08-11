using System.ComponentModel.DataAnnotations;

namespace EstudioGrabacionCRUD.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NombreArtistico { get; set; }

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(50)]
        public string? GeneroMusical { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relación: un cliente puede tener varias sesiones
        public ICollection<SesionGrabacion> Sesiones { get; set; } = new List<SesionGrabacion>();
    }
}