
using System;
using System.Collections.Generic;

namespace InstalacionEmta.Models;

public partial class Instalaciones : BaseEntity
{

    public string Numero_Instalacion { get; set; } = null!;

    public DateTime Fecha_Ingreso { get; set; }

    public string Estado { get; set; }

    public int Id_Cliente { get; set; }

    public int Id_Categorias { get; set; }

    public int Id_Empresas { get; set; }

    public int Id_Usuarios { get; set; }

    public virtual ICollection<Acometida> Acometida { get; set; } = new List<Acometida>();

    public virtual ICollection<CheckList> CheckLists { get; set; } = new List<CheckList>();

    public virtual Categoria IdCategoriasNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual EmpresasInstaladora IdEmpresasNavigation { get; set; } = null!;

    public virtual Usuario IdUsuariosNavigation { get; set; } = null!;

    public virtual ICollection<InstalacionesTecnicos> InstalacionesTecnicos { get; set; } = new List<InstalacionesTecnicos>();
}
