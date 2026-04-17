using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Categoria : BaseEntity
{

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Instalacione> Instalaciones { get; set; } = new List<Instalacione>();
}
