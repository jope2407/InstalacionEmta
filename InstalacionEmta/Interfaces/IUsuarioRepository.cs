using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{

    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario?> GetByEmailAsync(string email);
    }


}
