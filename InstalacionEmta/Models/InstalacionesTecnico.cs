using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InstalacionEmta.Models;

public partial class InstalacionesTecnicos : BaseEntity
{
    
    public int Id { get; set; }
    public int Id_Instalaciones { get; set; }

    public int Id_Tecnicos { get; set; }

    public string Tipo_Tecnico { get; set; } = string.Empty;


    public virtual Instalaciones IdInstalacionesNavigation { get; set; } = null!;

    public virtual Tecnico IdTecnicosNavigation { get; set; } = null!;
}
