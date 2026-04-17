using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class EmpresasInstaladora : BaseEntity
{
 
    public string Nombre { get; set; } = null!;

    public string? RazonSocial { get; set; }

    public string? Telefono { get; set; }

    public virtual ICollection<Instalacione> Instalaciones { get; set; } = new List<Instalacione>();
}
