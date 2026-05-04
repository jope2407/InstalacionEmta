using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IinstalacionRepository : IGenericRepository<Instalaciones>
    {
        Task<Instalaciones?> GetByNumeroInstalacionAsync(string numeroInstalacion);
        Task<PagedList<Instalaciones>> GetAllAsync(PostQueryFilter filter);
        

    }
}
