using ImportadorMovimientos.DTO;

namespace ImportadorMovimientos.Negocio
{
    public interface IMovimientoParser
    {
        bool TryParse(string linea, out MovimientoArchivoDto? movimiento, out string error);
    }
}
