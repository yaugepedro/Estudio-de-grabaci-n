using System.ComponentModel.DataAnnotations;

namespace EstudioGrabacionCRUD.Models
{
    public enum Especialidad
    {
        Mezcla,
        Masterizacion,
        GrabacionEnVivo,
        ProduccionMusical
    }

    public class IngenieroSonido
    {
        [Key]
        public int IngenieroId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public Especialidad Especialidad { get; set; } = Especialidad.Mezcla;

        [Range(0, 50)]
        public int AniosExperiencia { get; set; }

        public bool Disponible { get; set; } = true;

        // Relación: un ingeniero puede tener varias sesiones asignadas
        public ICollection<SesionGrabacion> Sesiones { get; set; } = new List<SesionGrabacion>();
    }
}