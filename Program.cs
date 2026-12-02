using ImportadorMovimientos.Data;
using Microsoft.EntityFrameworkCore;

namespace ImportadorMovimientos
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Prueba de la etapa: el contexto puede consultar Clientes y TiposMovimiento
            MovimientosDbContextFactory fabrica = new MovimientosDbContextFactory(
                "Server=(localdb)\\MSSQLLocalDB;Database=MovimientosDb;Trusted_Connection=True;TrustServerCertificate=True");

            using MovimientosDbContext contexto = fabrica.Crear();
            Console.WriteLine($"Clientes: {await contexto.Clientes.CountAsync()}");
            Console.WriteLine($"Tipos de movimiento: {await contexto.TiposMovimiento.CountAsync()}");
        }
    }
}
