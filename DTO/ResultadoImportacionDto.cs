namespace ImportadorMovimientos.DTO
{
    public class ResultadoImportacionDto
    {
        public int FilasGuardadas { get; set; }
        public int FilasRechazadas => Errores.Count;
        public List<string> Errores { get; } = new();
    }
}
