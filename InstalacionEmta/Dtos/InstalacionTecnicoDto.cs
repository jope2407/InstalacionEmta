namespace InstalacionEmta.Dtos
{
    public class InstalacionTecnicoDto
    {
        public int Id { get; set; }
        public int Id_Instalaciones { get; set; } 

        public int Id_Tecnicos { get; set; } 

        public string Tipo_Tecnico { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } 

    }
}
