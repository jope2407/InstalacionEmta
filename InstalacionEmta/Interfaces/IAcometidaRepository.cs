using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IAcometidaRepository : IGenericRepository<Acometida>
    {
        Task<Acometida?> GetByIdInstalacioneslAsync(int idInstalaciones);
        Task<PagedList<Acometida>> GetAllAsync(PostQueryFilter filter);
    }
}
