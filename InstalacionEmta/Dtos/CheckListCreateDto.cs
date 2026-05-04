namespace InstalacionEmta.Dtos
{
    public class CheckListCreateDto
    {
        public bool Confirmacion { get; set; }

        public string Observacion { get; set; }
        public int Id_Instalaciones { get; set; }

        public int Id_Usuarios { get; set; }
    }
}
