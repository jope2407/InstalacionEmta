using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class EmpresasInstaladora : BaseEntity
{
 
    public string Nombre { get; set; } = null!;

    public string Razon_Social { get; set; }

    public string Telefono { get; set; }

    public virtual ICollection<Instalaciones> Instalaciones { get; set; } = new List<Instalaciones>();
}
