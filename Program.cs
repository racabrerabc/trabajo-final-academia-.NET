using ImportadorMovimientos.Configuracion;
using ImportadorMovimientos.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ImportadorMovimientos
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                    .Build();

                string connectionString = configuration.GetConnectionString("MovimientosDb")
                    ?? throw new InvalidOperationException("Falta la cadena de conexion MovimientosDb en appsettings.json.");

                ConfiguracionBatch configuracion = configuration.GetSection("Importacion").Get<ConfiguracionBatch>()
                    ?? throw new InvalidOperationException("Falta la seccion Importacion en appsettings.json.");
                configuracion.Validar();

                MovimientosDbContextFactory fabrica = new MovimientosDbContextFactory(connectionString);

                // Prueba de la etapa: el contexto puede consultar Clientes y TiposMovimiento
                using MovimientosDbContext contexto = fabrica.Crear();
                Console.WriteLine($"Archivo configurado: {configuracion.ObtenerRutaCompleta()}");
                Console.WriteLine($"Clientes: {await contexto.Clientes.CountAsync()}");
                Console.WriteLine($"Tipos de movimiento: {await contexto.TiposMovimiento.CountAsync()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
    }
}
