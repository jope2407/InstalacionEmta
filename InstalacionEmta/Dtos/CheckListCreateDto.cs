namespace InstalacionEmta.Dtos
{
    public class CheckListCreateDto
    {
        public bool Confirmacion { get; set; }

        public string Observacion { get; set; }
        public int IdInstalaciones { get; set; }

        public int IdUsuarios { get; set; }
    }
}
