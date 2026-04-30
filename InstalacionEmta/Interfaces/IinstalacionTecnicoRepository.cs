using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IinstalacionTecnicoRepository : IGenericRepository<InstalacionesTecnicos>
    {
        Task<InstalacionesTecnicos?> GetByTipoTecnicoAsync(string tipoTecnico);
        Task<PagedList<InstalacionesTecnicos>> GetAllAsync(PostQueryFilter filter);
    }
    
}
