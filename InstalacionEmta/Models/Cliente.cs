using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Cliente : BaseEntity
{
 

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Ci { get; set; }

    public string Barrio { get; set; }

    public string CodigoPlus { get; set; }

    public string Direccion { get; set; }

    public string Piso { get; set; }

    public string Razon_Social { get; set; }

  

    public virtual ICollection<Instalaciones> Instalaciones { get; set; } = new List<Instalaciones>();
}
