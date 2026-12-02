using System.Globalization;
using ImportadorMovimientos.DTO;

namespace ImportadorMovimientos.Negocio
{
    // Responsabilidad: validar el FORMATO de la linea y convertirla en DTO.
    public class MovimientoCsvParser : IMovimientoParser
    {
        private const char Separador = ';';
        private const int CantidadColumnas = 4;
        private const string FormatoFecha = "yyyy-MM-dd";

        public bool TryParse(string linea, out MovimientoArchivoDto? movimiento, out string error)
        {
            movimiento = null;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(linea))
            {
                error = "Linea vacia";
                return false;
            }

            string[] campos = linea.Split(Separador);

            if (campos.Length != CantidadColumnas)
            {
                error = $"Cantidad de columnas incorrecta (se esperaban {CantidadColumnas} y llegaron {campos.Length})";
                return false;
            }

            string dni = campos[0].Trim();
            string textoFecha = campos[1].Trim();
            string codigoTipo = campos[2].Trim().ToUpperInvariant();
            string textoImporte = campos[3].Trim();

            if (string.IsNullOrWhiteSpace(dni))
            {
                error = "DNI vacio";
                return false;
            }

            if (!DateTime.TryParseExact(
                textoFecha,
                FormatoFecha,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                error = $"Fecha invalida: '{textoFecha}' (formato esperado {FormatoFecha})";
                return false;
            }

            if (string.IsNullOrWhiteSpace(codigoTipo))
            {
                error = "Tipo de movimiento vacio";
                return false;
            }

            // Punto decimal, sin separador de miles; se permite signo para que el
            // validador rechace negativos con el motivo correcto.
            if (!decimal.TryParse(
                textoImporte,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out decimal importe))
            {
                error = $"Importe no numerico: '{textoImporte}'";
                return false;
            }

            movimiento = new MovimientoArchivoDto
            {
                Dni = dni,
                Fecha = fecha,
                CodigoTipo = codigoTipo,
                Importe = importe
            };

            return true;
        }
    }
}
