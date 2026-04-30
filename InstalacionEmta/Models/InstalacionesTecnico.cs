using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InstalacionEmta.Models;

public partial class InstalacionesTecnicos : BaseEntity
{
    
    public int Id { get; set; }
    public int IdInstalaciones { get; set; }

    public int IdTecnicos { get; set; }

    public string TipoTecnico { get; set; }


    public virtual Instalaciones IdInstalacionesNavigation { get; set; } = null!;

    public virtual Tecnico IdTecnicosNavigation { get; set; } = null!;
}
