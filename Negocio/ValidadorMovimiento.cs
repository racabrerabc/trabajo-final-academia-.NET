using ImportadorMovimientos.DTO;

namespace ImportadorMovimientos.Negocio
{
    // Responsabilidad: aplicar REGLAS. Devuelve null si es valido o el motivo del rechazo.
    public class ValidadorMovimiento : IValidadorMovimiento
    {
        private readonly IReadOnlyDictionary<string, int> _clientesPorDni;
        private readonly IReadOnlyDictionary<string, int> _tiposPorCodigo;

        public ValidadorMovimiento(
            IReadOnlyDictionary<string, int> clientesPorDni,
            IReadOnlyDictionary<string, int> tiposPorCodigo)
        {
            ArgumentNullException.ThrowIfNull(clientesPorDni);
            ArgumentNullException.ThrowIfNull(tiposPorCodigo);

            _clientesPorDni = clientesPorDni;
            _tiposPorCodigo = tiposPorCodigo;
        }

        public string? Validar(MovimientoArchivoDto movimiento)
        {
            ArgumentNullException.ThrowIfNull(movimiento);

            if (!TieneImporteValido(movimiento))
            {
                return "El importe debe ser mayor a cero";
            }

            if (!TieneClienteExistente(movimiento))
            {
                return $"No existe un cliente con DNI {movimiento.Dni}";
            }

            if (!TieneTipoExistente(movimiento))
            {
                return $"Tipo de movimiento inexistente: {movimiento.CodigoTipo}";
            }

            return null;
        }

        private bool TieneImporteValido(MovimientoArchivoDto movimiento)
        {
            return movimiento.Importe > 0;
        }

        private bool TieneClienteExistente(MovimientoArchivoDto movimiento)
        {
            return _clientesPorDni.ContainsKey(movimiento.Dni);
        }

        private bool TieneTipoExistente(MovimientoArchivoDto movimiento)
        {
            return _tiposPorCodigo.ContainsKey(movimiento.CodigoTipo);
        }
    }
}
