namespace InstalacionEmta.Dtos
{
    public class AcometidasUpdateDto
    {
        
        public DateTime? FechaSolicitud { get; set; }

        public DateTime? FechaEjecucion { get; set; }

        public string? SubirArchivo { get; set; }

        public bool? Imprimir { get; set; }

        public int IdInstalaciones { get; set; }
    }
}
