using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class InstalacionesTecnico : BaseEntity
{
    public int IdInstalaciones { get; set; }

    public int IdTecnicos { get; set; }

    public string? TipoTecnico { get; set; }

    public virtual Instalacione IdInstalacionesNavigation { get; set; } = null!;

    public virtual Tecnico IdTecnicosNavigation { get; set; } = null!;
}
