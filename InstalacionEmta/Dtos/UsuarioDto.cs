using System.ComponentModel.DataAnnotations;

namespace InstalacionEmta.Dtos
{
    public class UsuarioDto
    {
        public string Id{ get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Apellido { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Correo { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]

        public DateTime FechaRegistro { get; set; }
        public string Clave { get; set; } = string.Empty;
        
        
    }
}
