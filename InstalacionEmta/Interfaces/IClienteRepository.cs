using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        Task<Cliente?> GetByNombresAsync(string nombres);
        Task<PagedList<Cliente>> GetAllAsync(PostQueryFilter filter);
    }
}
