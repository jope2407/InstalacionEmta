namespace InstalacionEmta.Dtos
{
    public class InstalacionesDto
    {
        public int Id { get; set; }

        public string Numero_Instalacion { get; set; } = null!;

        public DateTime Fecha_Ingreso { get; set; }

        public string Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        public int Id_Cliente { get; set; }

        public int Id_Categorias { get; set; }

        public int Id_Empresas { get; set; }

        public int Id_Usuarios { get; set; }

    }
}
