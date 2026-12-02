namespace ImportadorMovimientos.Configuracion
{
    public class ConfiguracionBatch
    {
        public string RutaArchivo { get; set; } = string.Empty;
        public int CantidadPorLote { get; set; } = 100;
        public bool MostrarDetalleEnConsola { get; set; }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(RutaArchivo))
            {
                throw new InvalidOperationException("RutaArchivo es obligatoria en la configuracion.");
            }

            if (CantidadPorLote <= 0)
            {
                throw new InvalidOperationException("CantidadPorLote debe ser mayor a cero.");
            }
        }

        public string ObtenerRutaCompleta()
        {
            return Path.IsPathRooted(RutaArchivo)
                ? RutaArchivo
                : Path.Combine(AppContext.BaseDirectory, RutaArchivo);
        }
    }
}
