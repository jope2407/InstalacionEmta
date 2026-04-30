using System.ComponentModel.DataAnnotations;

namespace InstalacionEmta.Dtos
{
    public class UsuarioDto
    {
        public int Id{ get; set; } 
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public string Clave { get; set; } = string.Empty;
        
        
    }
}
