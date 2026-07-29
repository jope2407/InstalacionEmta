namespace InstalacionEmta.Dtos
{
    public class AcometidasCreateDto
    {

        public DateTime Fecha_Solicitud { get; set; }

        public DateTime Fecha_Ejecucion { get; set; }

   

        public IFormFile Documento { get; set; }
        public bool Imprimir { get; set; }

        public int Id_Instalaciones { get; set; }
    }
}
