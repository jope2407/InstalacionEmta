namespace InstalacionEmta.Dtos
{
    public class InstalacionesDto
    {
        public int? Id { get; set; } 
        public string NumeroInstalacion { get; set; } = null!;

        public string? Nombres { get; set; } = string.Empty;

        public string? Ci { get; set; } = string.Empty;

        public string? Barrio { get; set; } = string.Empty;

        public string? CodigoPlus { get; set; } = string.Empty;

        public string? Direccion { get; set; } = string.Empty;

        public string? Piso { get; set; } = string.Empty;

        public string? RazonSocial { get; set; } = string.Empty;

        public DateTime? FechaIngreso { get; set; }

        public string? Estado { get; set; } = string.Empty;

        public int? IdCategorias { get; set; }

        public int? IdEmpresas { get; set; }

        public int? IdUsuarios { get; set; }

    }
}
