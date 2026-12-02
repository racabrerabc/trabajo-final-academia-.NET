using Microsoft.EntityFrameworkCore;

namespace ImportadorMovimientos.Data
{
    public class MovimientosDbContextFactory
    {
        private readonly string _connectionString;

        public MovimientosDbContextFactory(string connectionString)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? throw new ArgumentException("La cadena de conexion es obligatoria.", nameof(connectionString))
                : connectionString;
        }

        // Devuelve un contexto nuevo en cada llamada. Quien lo usa lo dispone con using.
        public MovimientosDbContext Crear()
        {
            DbContextOptions<MovimientosDbContext> opciones = new DbContextOptionsBuilder<MovimientosDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            return new MovimientosDbContext(opciones);
        }
    }
}
