using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface ITecnicoRepository : IGenericRepository<Tecnico>
    {
        Task<Tecnico?> GetByNombrelAsync(string nombre);
        Task<PagedList<Tecnico>> GetAllAsync(PostQueryFilter filter);
    }
    
}
