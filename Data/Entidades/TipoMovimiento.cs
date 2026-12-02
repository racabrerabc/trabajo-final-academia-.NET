namespace ImportadorMovimientos.Data.Entidades
{
    public class TipoMovimiento
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
