using ImportadorMovimientos.Configuracion;
using ImportadorMovimientos.Data;
using ImportadorMovimientos.Data.Entidades;
using ImportadorMovimientos.DTO;
using ImportadorMovimientos.Negocio;
using Microsoft.EntityFrameworkCore;

namespace ImportadorMovimientos.Aplicacion
{
    // Responsabilidad: coordinar el caso de uso "importar el archivo".
    // No conoce SQL; usa el contexto que le da la fabrica.
    public class ImportadorMovimientosService
    {
        private readonly MovimientosDbContextFactory _fabrica;
        private readonly IMovimientoParser _parser;
        private readonly ConfiguracionBatch _configuracion;

        public ImportadorMovimientosService(
            MovimientosDbContextFactory fabrica,
            IMovimientoParser parser,
            ConfiguracionBatch configuracion)
        {
            ArgumentNullException.ThrowIfNull(fabrica);
            ArgumentNullException.ThrowIfNull(parser);
            ArgumentNullException.ThrowIfNull(configuracion);

            _fabrica = fabrica;
            _parser = parser;
            _configuracion = configuracion;
        }

        public async Task<ResultadoImportacionDto> EjecutarAsync(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("No se encontro el archivo de movimientos.", rutaArchivo);
            }

            ResultadoImportacionDto resultado = new();

            using MovimientosDbContext contexto = _fabrica.Crear();

            // Catalogos precargados una sola vez (clientes y tipos ya existen en la base).
            Dictionary<string, int> clientesPorDni = await contexto.Clientes
                .AsNoTracking()
                .ToDictionaryAsync(c => c.Dni, c => c.Id);

            Dictionary<string, int> tiposPorCodigo = await contexto.TiposMovimiento
                .AsNoTracking()
                .ToDictionaryAsync(t => t.Codigo.ToUpper(), t => t.Id);

            IValidadorMovimiento validador = new ValidadorMovimiento(clientesPorDni, tiposPorCodigo);

            int lineaActual = 0;
            int pendientesDeGuardar = 0;

            try
            {
                foreach (string linea in File.ReadLines(rutaArchivo))
                {
                    lineaActual++;

                    if (lineaActual == 1)
                    {
                        continue; // cabecera
                    }

                    if (!_parser.TryParse(linea, out MovimientoArchivoDto? dto, out string errorParse))
                    {
                        RegistrarRechazo(resultado, lineaActual, errorParse, linea);
                        continue;
                    }

                    string? errorValidacion = validador.Validar(dto!);
                    if (errorValidacion is not null)
                    {
                        RegistrarRechazo(resultado, lineaActual, errorValidacion, linea);
                        continue;
                    }

                    contexto.Movimientos.Add(new Movimiento
                    {
                        ClienteId = clientesPorDni[dto!.Dni],
                        TipoMovimientoId = tiposPorCodigo[dto.CodigoTipo],
                        Fecha = DateOnly.FromDateTime(dto.Fecha),
                        Importe = dto.Importe
                    });
                    pendientesDeGuardar++;

                    if (_configuracion.MostrarDetalleEnConsola)
                    {
                        Console.WriteLine($"OK linea {lineaActual}: {dto.Dni} {dto.CodigoTipo} {dto.Importe:0.00}");
                    }

                    if (pendientesDeGuardar == _configuracion.CantidadPorLote)
                    {
                        resultado.FilasGuardadas += await GuardarLoteAsync(contexto);
                        pendientesDeGuardar = 0;
                    }
                }

                if (pendientesDeGuardar > 0)
                {
                    resultado.FilasGuardadas += await GuardarLoteAsync(contexto);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message} - Linea actual {lineaActual}");
                throw; // falla tecnica: se detiene el batch
            }

            return resultado;
        }

        private static async Task<int> GuardarLoteAsync(MovimientosDbContext contexto)
        {
            int guardados = await contexto.SaveChangesAsync();
            contexto.ChangeTracker.Clear(); // no acumular entidades en memoria
            return guardados;
        }

        private static void RegistrarRechazo(ResultadoImportacionDto resultado, int lineaActual, string motivo, string linea)
        {
            Console.WriteLine($"ERROR linea {lineaActual}: {motivo}");
            resultado.Errores.Add($"Linea {lineaActual}: {motivo} | {linea}");
        }
    }
}
