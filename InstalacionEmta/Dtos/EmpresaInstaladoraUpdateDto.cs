namespace InstalacionEmta.Dtos
{
    public class EmpresaInstaladoraUpdateDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        public string Razon_Social { get; set; }

        public string Telefono { get; set; }
    }
}
