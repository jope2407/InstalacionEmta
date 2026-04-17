namespace InstalacionEmta.Interfaces
{
    public interface IUnitOfWork
    {
        IUsuarioRepository Usuarios { get; }
        Task<int> SaveChangesAsync();
    }
}
