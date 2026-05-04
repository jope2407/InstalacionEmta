namespace InstalacionEmta.Dtos
{
    public class CheckListDto
    {
        public int Id { get; set; }
        public bool Confirmacion { get; set; }

        public string? Observacion { get; set; }

        public int Id_Instalaciones { get; set; }

        public int Id_Usuarios { get; set; }
        public DateTime FechaRegistro { get; set; } 
    }
}
