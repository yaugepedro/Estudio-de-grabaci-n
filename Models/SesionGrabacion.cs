using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstudioGrabacionCRUD.Models
{
    public enum EstadoSesion
    {
        Reservada,
        Confirmada,
        EnCurso,
        Completada,
        Cancelada,
        Reprogramada
    }

    public class SesionGrabacion
    {
        [Key]
        public int SesionId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CodigoReserva { get; set; } = string.Empty; // Ej: "RES-2026-001"

        [ForeignKey(nameof(Cliente))]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [ForeignKey(nameof(Sala))]
        public int SalaId { get; set; }
        public SalaGrabacion? Sala { get; set; }

        [ForeignKey(nameof(Ingeniero))]
        public int? IngenieroId { get; set; }
        public IngenieroSonido? Ingeniero { get; set; }

        [Required]
        public DateTime FechaHoraInicio { get; set; }

        [Required]
        public DateTime FechaHoraFin { get; set; }

        public EstadoSesion Estado { get; set; } = EstadoSesion.Reservada;

        [MaxLength(500)]
        public string? Notas { get; set; }

        [Range(0, 100000)]
        public decimal CostoTotal { get; set; }

        public DateTime FechaCreacionReserva { get; set; } = DateTime.Now;
    }
}