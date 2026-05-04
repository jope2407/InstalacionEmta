namespace InstalacionEmta.Dtos
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Ci { get; set; } = string.Empty;

        public string Barrio { get; set; } = string.Empty;

        public string CodigoPlus { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public string Piso { get; set; } = string.Empty;

        public string Razon_Social { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }

    }
}
