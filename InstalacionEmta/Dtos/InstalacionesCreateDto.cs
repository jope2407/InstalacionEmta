namespace InstalacionEmta.Dtos
{
    public class InstalacionesCreateDto
    {
        public string NumeroInstalacion { get; set; } = null!;

        public string Nombres { get; set; }

        public string Ci { get; set; }

        public string Barrio { get; set; }

        public string CodigoPlus { get; set; }

        public string Direccion { get; set; }

        public string Piso { get; set; }

        public string RazonSocial { get; set; }

        public DateTime? FechaIngreso { get; set; }

        public string Estado { get; set; }
        public int? IdCategorias { get; set; }

        public int? IdEmpresas { get; set; }

        public int? IdUsuarios { get; set; }


    }
}
