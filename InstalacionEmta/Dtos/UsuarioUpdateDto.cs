namespace InstalacionEmta.Dtos
{
        public class UsuarioUpdateDto
        {
            public int Id { get; set; }
           
            public string Nombre { get; set; }

            public string Apellido { get; set; }
            public string Carnet { get; set; }
            public string Rol { get; set; }
            public string Correo { get; set; }
            public string Clave { get; set; }
    }
    
}
