namespace InstalacionEmta.Dtos
{
    public class UsuarioCreateDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Carnet { get; set; }
        public string Rol { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
    }
}
