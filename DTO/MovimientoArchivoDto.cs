namespace ImportadorMovimientos.DTO
{
    // Representa una fila del CSV ya parseada (todavia sin validar reglas).
    public class MovimientoArchivoDto
    {
        public string Dni { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string CodigoTipo { get; set; } = string.Empty;
        public decimal Importe { get; set; }
    }
}
