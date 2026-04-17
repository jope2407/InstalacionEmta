using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Tecnico : BaseEntity
{
  
    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Especialidad { get; set; }



    public virtual ICollection<InstalacionesTecnico> InstalacionesTecnicos { get; set; } = new List<InstalacionesTecnico>();
}
