namespace InstalacionEmta.Dtos
{
    public class CategoriaUpdateDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        public string Descripcion { get; set; }
    }
}
