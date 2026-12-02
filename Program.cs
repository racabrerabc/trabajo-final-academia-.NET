using ImportadorMovimientos.Aplicacion;
using ImportadorMovimientos.Configuracion;
using ImportadorMovimientos.Data;
using ImportadorMovimientos.DTO;
using ImportadorMovimientos.Negocio;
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

                // Armado manual de objetos (sin contenedor de DI)
                MovimientosDbContextFactory fabrica = new MovimientosDbContextFactory(connectionString);
                IMovimientoParser parser = new MovimientoCsvParser();
                ImportadorMovimientosService importador = new ImportadorMovimientosService(fabrica, parser, configuracion);
                ReporteClientesService reporte = new ReporteClientesService(fabrica);

                // Pista de la consigna: comprobar que el contexto puede consultar Clientes y TiposMovimiento
                using (MovimientosDbContext contexto = fabrica.Crear())
                {
                    int cantidadClientes = await contexto.Clientes.CountAsync();
                    int cantidadTipos = await contexto.TiposMovimiento.CountAsync();
                    Console.WriteLine($"Base accesible: {cantidadClientes} clientes, {cantidadTipos} tipos de movimiento.");
                }

                string rutaArchivo = configuracion.ObtenerRutaCompleta();
                Console.WriteLine($"Procesando archivo: {rutaArchivo}");

                ResultadoImportacionDto resultado = await importador.EjecutarAsync(rutaArchivo);

                Console.WriteLine("\n----------Resultado de la importacion----------");
                Console.WriteLine($"Filas guardadas: {resultado.FilasGuardadas}");
                Console.WriteLine($"Filas rechazadas: {resultado.FilasRechazadas}");

                foreach (string error in resultado.Errores)
                {
                    Console.WriteLine($"Rechazada -> {error}");
                }

                // Reporte: nueva consulta a la base (contexto nuevo), no usa datos del CSV
                List<ResumenClienteDto> resumen = await reporte.ObtenerResumenAsync();
                reporte.Imprimir(resumen);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"ERROR: {ex.Message} ({ex.FileName})");
                Environment.ExitCode = 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
    }
}
