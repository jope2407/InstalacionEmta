namespace InstalacionEmta.Dtos
{
    public class AcometidasDto
    {
        public int Id { get; set; }
        public DateTime Fecha_Solicitud { get; set; }

        public DateTime Fecha_Ejecucion { get; set; }

        public string Subir_Archivo { get; set; }
        

        public bool Imprimir { get; set; }

        public int Id_Instalaciones { get; set; }
        public DateTime FechaRegistro { get; set; } 
    }
}
