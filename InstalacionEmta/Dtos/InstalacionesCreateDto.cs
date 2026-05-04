namespace InstalacionEmta.Dtos
{
    public class InstalacionesCreateDto
    {
            public string Numero_Instalacion { get; set; } = null!;

            public DateTime Fecha_Ingreso { get; set; }

            public string Estado { get; set; }

            public int Id_Cliente { get; set; }

            public int Id_Categorias { get; set; }

            public int Id_Empresas { get; set; }

            public int Id_Usuarios { get; set; }

        }
}




