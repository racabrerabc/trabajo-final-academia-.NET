using System.Globalization;
using ImportadorMovimientos.Data;
using ImportadorMovimientos.Data.Entidades;
using ImportadorMovimientos.DTO;
using Microsoft.EntityFrameworkCore;

namespace ImportadorMovimientos.Aplicacion
{
    // Responsabilidad: armar el resumen por cliente a partir de los datos PERSISTIDOS.
    public class ReporteClientesService
    {
        private const string CodigoIngreso = "INGRESO";
        private const string CodigoEgreso = "EGRESO";
        private static readonly CultureInfo CulturaSalida = new("es-AR");

        private readonly MovimientosDbContextFactory _fabrica;

        public ReporteClientesService(MovimientosDbContextFactory fabrica)
        {
            ArgumentNullException.ThrowIfNull(fabrica);
            _fabrica = fabrica;
        }

        public async Task<List<ResumenClienteDto>> ObtenerResumenAsync()
        {
            using MovimientosDbContext contexto = _fabrica.Crear(); // contexto NUEVO: consulta fresca

            List<Cliente> clientes = await contexto.Clientes
                .AsNoTracking()
                .Include(c => c.Movimientos)
                    .ThenInclude(m => m.TipoMovimiento)
                .Where(c => c.Movimientos.Any())
                .OrderBy(c => c.Dni)
                .ToListAsync();

            return clientes
                .Select(c => new ResumenClienteDto
                {
                    Dni = c.Dni,
                    Nombre = c.Nombre,
                    CantidadMovimientos = c.Movimientos.Count,
                    TotalIngresos = c.Movimientos
                        .Where(m => m.TipoMovimiento.Codigo == CodigoIngreso)
                        .Sum(m => m.Importe),
                    TotalEgresos = c.Movimientos
                        .Where(m => m.TipoMovimiento.Codigo == CodigoEgreso)
                        .Sum(m => m.Importe)
                })
                .ToList();
        }

        public void Imprimir(List<ResumenClienteDto> resumen)
        {
            Console.WriteLine("\n----------Resumen por cliente----------");

            if (resumen.Count == 0)
            {
                Console.WriteLine("No hay clientes con movimientos.");
                return;
            }

            foreach (ResumenClienteDto cliente in resumen)
            {
                Console.WriteLine(
                    $"DNI: {cliente.Dni} | Nombre: {cliente.Nombre} | " +
                    $"Movimientos: {cliente.CantidadMovimientos} | " +
                    $"Ingresos: {Formatear(cliente.TotalIngresos)} | " +
                    $"Egresos: {Formatear(cliente.TotalEgresos)} | " +
                    $"Saldo neto: {Formatear(cliente.SaldoNeto)}");
            }
        }

        private static string Formatear(decimal importe)
        {
            return importe.ToString("0.00", CulturaSalida);
        }
    }
}
