using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Acometida : BaseEntity
{

    public DateTime? Fecha_Solicitud { get; set; }

    public DateTime? Fecha_Ejecucion { get; set; }

    public string? Subir_Archivo { get; set; }

    public bool? Imprimir { get; set; }

    public int Id_Instalaciones { get; set; }

    public virtual Instalaciones IdInstalacionesNavigation { get; set; } = null!;
}
