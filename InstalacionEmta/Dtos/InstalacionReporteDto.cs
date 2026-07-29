namespace InstalacionEmta.Dtos
{
    public class InstalacionReporteDto
    {
        public int Id { get; set; }

        public string Numero_Instalacion { get; set; } = null!;

        public DateTime Fecha_Ingreso { get; set; }

        public string Estado { get; set; }

        public DateTime FechaRegistro { get; set    ; }

        public string Nombre_Cliente { get; set; }

        public string Nombre_Categorias { get; set; }

        public string Nombre_Empresas { get; set; }

        public string Nombre_Usuarios { get; set; }
    }
}
