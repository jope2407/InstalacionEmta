namespace InstalacionEmta.Dtos
{
    public class InstalacionTecnicoCreateDto
    {
        public int Id_Instalaciones { get; set; }

        public int Id_Tecnicos { get; set; }
        public string Tipo_Tecnico { get; set; } = string.Empty;
    }
}
