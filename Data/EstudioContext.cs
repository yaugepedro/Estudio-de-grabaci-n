using Microsoft.EntityFrameworkCore;
using EstudioGrabacionCRUD.Models;

namespace EstudioGrabacionCRUD.Data
{
    public class EstudioContext : DbContext
    {
        public EstudioContext(DbContextOptions<EstudioContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<IngenieroSonido> Ingenieros { get; set; } = null!;
        public DbSet<SalaGrabacion> Salas { get; set; } = null!;
        public DbSet<SesionGrabacion> Sesiones { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SesionGrabacion>()
                .HasIndex(s => s.CodigoReserva)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            modelBuilder.Entity<SesionGrabacion>()
                .HasOne(s => s.Cliente)
                .WithMany(c => c.Sesiones)
                .HasForeignKey(s => s.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SesionGrabacion>()
                .HasOne(s => s.Sala)
                .WithMany(sa => sa.Sesiones)
                .HasForeignKey(s => s.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SesionGrabacion>()
                .HasOne(s => s.Ingeniero)
                .WithMany(i => i.Sesiones)
                .HasForeignKey(s => s.IngenieroId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SalaGrabacion>()
                .Property(s => s.TarifaPorHora)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<SesionGrabacion>()
                .Property(s => s.CostoTotal)
                .HasColumnType("decimal(10,2)");
        }
    }
}