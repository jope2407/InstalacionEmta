using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class CheckList : BaseEntity
{
   
    public bool Confirmacion { get; set; }

    public string? Observacion { get; set; }

    public int Id_Instalaciones { get; set; }

    public int Id_Usuarios { get; set; }

    public virtual Instalaciones IdInstalacionesNavigation { get; set; } = null!;

    public virtual Usuario IdUsuariosNavigation { get; set; } = null!;
}
