namespace ImportadorMovimientos.Data.Entidades
{
    public class Movimiento
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int TipoMovimientoId { get; set; }
        public DateOnly Fecha { get; set; }      // columna DATE -> EF Core 8 usa DateOnly
        public decimal Importe { get; set; }

        public virtual Cliente Cliente { get; set; } = null!;
        public virtual TipoMovimiento TipoMovimiento { get; set; } = null!;
    }
}
