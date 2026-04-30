using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Instalaciones : BaseEntity
{

    public string NumeroInstalacion { get; set; } = null!;

    public string? Nombres { get; set; }

    public string? Ci { get; set; }

    public string? Barrio { get; set; }

    public string? CodigoPlus { get; set; }

    public string? Direccion { get; set; }

    public string? Piso { get; set; }

    public string? RazonSocial { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Estado { get; set; }

    public int IdCategorias { get; set; }

    public int IdEmpresas { get; set; }

    public int IdUsuarios { get; set; }

    public virtual ICollection<Acometida> Acometida { get; set; } = new List<Acometida>();

    public virtual ICollection<CheckList> CheckLists { get; set; } = new List<CheckList>();

    public virtual Categoria IdCategoriasNavigation { get; set; } = null!;

    public virtual EmpresasInstaladora IdEmpresasNavigation { get; set; } = null!;

    public virtual Usuario IdUsuariosNavigation { get; set; } = null!;

    public virtual ICollection<InstalacionesTecnicos> InstalacionesTecnicos { get; set; } = new List<InstalacionesTecnicos>();
}