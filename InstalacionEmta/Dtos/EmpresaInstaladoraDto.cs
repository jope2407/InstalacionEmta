using InstalacionEmta.Models;

namespace InstalacionEmta.Dtos
{
    public class EmpresaInstaladoraDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        public string Razon_Social { get; set; }

        public string Telefono { get; set; }
        public DateTime FechaRegistro { get; set; } 


    }
}
