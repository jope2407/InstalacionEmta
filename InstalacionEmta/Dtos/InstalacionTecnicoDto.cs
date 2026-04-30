namespace InstalacionEmta.Dtos
{
    public class InstalacionTecnicoDto
    {
        public int Id { get; set; }
        public int IdInstalaciones { get; set; } 

        public int IdTecnicos { get; set; } 

        public string TipoTecnico { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } 

    }
}
