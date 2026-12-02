using ImportadorMovimientos.DTO;

namespace ImportadorMovimientos.Negocio
{
    public interface IValidadorMovimiento
    {
        string? Validar(MovimientoArchivoDto movimiento);
    }
}
