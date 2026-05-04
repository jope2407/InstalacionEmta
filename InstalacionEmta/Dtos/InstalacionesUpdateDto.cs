namespace InstalacionEmta.Dtos
{
    public class InstalacionesUpdateDto

    {
        public int Id { get; set; }
        public string Numero_Instalacion { get; set; } = null!;

        public DateTime Fecha_Ingreso { get; set; }

        public string Estado { get; set; }



    }
}
