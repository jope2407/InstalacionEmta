namespace InstalacionEmta.Interfaces
{
    public interface IUnitOfWork
    {
        IUsuarioRepository Usuarios { get; }
        ITecnicoRepository Tecnicos { get; }
        IinstalacionTecnicoRepository InstalacionesTecnicos { get; }
        IinstalacionRepository Instalaciones { get; }
        IEmpsesasInstaladorasRepository EmpresasInstaladora { get; }
        ICheckListRepository CheckList { get; }
        ICategoriaRepository Categoria { get; }
        IAcometidaRepository Acometida { get; }
        IClienteRepository Clientes { get; }
        Task<int> SaveChangesAsync();
    }
   
}
