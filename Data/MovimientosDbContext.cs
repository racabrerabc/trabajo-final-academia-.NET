using ImportadorMovimientos.Data.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ImportadorMovimientos.Data
{
    // Contexto equivalente al que genera "dotnet ef dbcontext scaffold" (Database First).
    public class MovimientosDbContext : DbContext
    {
        public MovimientosDbContext(DbContextOptions<MovimientosDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<TipoMovimiento> TiposMovimiento { get; set; }
        public virtual DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(entidad =>
            {
                entidad.ToTable("Clientes");
                entidad.HasIndex(c => c.Dni).IsUnique();
                entidad.Property(c => c.Dni).HasMaxLength(20).IsUnicode(false);
                entidad.Property(c => c.Nombre).HasMaxLength(100);
            });

            modelBuilder.Entity<TipoMovimiento>(entidad =>
            {
                entidad.ToTable("TiposMovimiento");
                entidad.HasIndex(t => t.Codigo).IsUnique();
                entidad.Property(t => t.Codigo).HasMaxLength(10).IsUnicode(false);
                entidad.Property(t => t.Descripcion).HasMaxLength(100);
            });

            modelBuilder.Entity<Movimiento>(entidad =>
            {
                entidad.ToTable("Movimientos");
                entidad.Property(m => m.Importe).HasPrecision(18, 2);

                entidad.HasOne(m => m.Cliente)
                    .WithMany(c => c.Movimientos)
                    .HasForeignKey(m => m.ClienteId);

                entidad.HasOne(m => m.TipoMovimiento)
                    .WithMany(t => t.Movimientos)
                    .HasForeignKey(m => m.TipoMovimientoId);
            });
        }
    }
}
