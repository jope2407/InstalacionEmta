using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
   
    public interface ICategoriaRepository : IGenericRepository<Categoria>
    {
        Task<Categoria?> GetByNombrelAsync(string nombre);
        Task<PagedList<Categoria>> GetAllAsync(PostQueryFilter filter);
    }
}
