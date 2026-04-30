namespace InstalacionEmta.Dtos
{
    public class CheckListDto
    {
        public int Id { get; set; }
        public bool Confirmacion { get; set; }

        public string? Observacion { get; set; }

        public int IdInstalaciones { get; set; }

        public int IdUsuarios { get; set; }
        public DateTime FechaRegistro { get; set; } 
    }
}
