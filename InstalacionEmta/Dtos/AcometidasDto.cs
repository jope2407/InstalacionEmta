namespace InstalacionEmta.Dtos
{
    public class AcometidasDto
    {
        public int Id { get; set; }
        public DateTime? FechaSolicitud { get; set; }

        public DateTime? FechaEjecucion { get; set; }

        public string? SubirArchivo { get; set; }

        public bool? Imprimir { get; set; }

        public int IdInstalaciones { get; set; }
        public DateTime FechaRegistro { get; set; } 
    }
}
