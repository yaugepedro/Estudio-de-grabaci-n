using System.ComponentModel.DataAnnotations;

namespace EstudioGrabacionCRUD.Models
{
    public enum TipoSala
    {
        GrabacionVocal,
        GrabacionBanda,
        MezclaMasterizacion,
        Ensayo
    }

    public class SalaGrabacion
    {
        [Key]
        public int SalaId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty; // Ej: "Sala A", "Sala Live Room"

        public TipoSala Tipo { get; set; } = TipoSala.GrabacionVocal;

        [Range(1, 30)]
        public int CapacidadPersonas { get; set; }

        [MaxLength(300)]
        public string? EquipamientoDestacado { get; set; } // Ej: "Neumann U87, Consola SSL"

        [Range(0, 10000)]
        public decimal TarifaPorHora { get; set; }

        public bool Activa { get; set; } = true;

        // Relación
        public ICollection<SesionGrabacion> Sesiones { get; set; } = new List<SesionGrabacion>();
    }
}