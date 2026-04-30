using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Acometida : BaseEntity
{

    public DateTime? FechaSolicitud { get; set; }

    public DateTime? FechaEjecucion { get; set; }

    public string? SubirArchivo { get; set; }

    public bool? Imprimir { get; set; }

    public int IdInstalaciones { get; set; }

    public virtual Instalaciones IdInstalacionesNavigation { get; set; } = null!;
}
