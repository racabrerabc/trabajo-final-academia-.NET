namespace ImportadorMovimientos.DTO
{
    public class ResumenClienteDto
    {
        public string Dni { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CantidadMovimientos { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal SaldoNeto => TotalIngresos - TotalEgresos;
    }
}
