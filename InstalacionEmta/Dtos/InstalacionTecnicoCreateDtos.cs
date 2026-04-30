namespace InstalacionEmta.Dtos
{
    public class InstalacionTecnicoCreateDto
    {
        public int IdInstalaciones { get; set; }

        public int IdTecnicos { get; set; }
        public string TipoTecnico { get; set; } = string.Empty;
    }
}
