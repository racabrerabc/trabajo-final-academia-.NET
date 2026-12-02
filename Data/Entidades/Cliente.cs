namespace ImportadorMovimientos.Data.Entidades
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Dni { get; set; } = null!;
        public string Nombre { get; set; } = null!;

        public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
