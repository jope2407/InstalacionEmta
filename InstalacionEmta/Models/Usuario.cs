using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Usuario : BaseEntity
{
    
    public string Rol { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Carnet { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Clave { get; set; } = null!;

 

    public virtual ICollection<CheckList> CheckLists { get; set; } = new List<CheckList>();

    public virtual ICollection<Instalaciones> Instalaciones { get; set; } = new List<Instalaciones>();
}
