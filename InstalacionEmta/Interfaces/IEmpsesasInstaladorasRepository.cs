using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IEmpsesasInstaladorasRepository : IGenericRepository<EmpresasInstaladora>
    {
        Task<EmpresasInstaladora?> GetByNombreAsync(string nombre);
        Task<PagedList<EmpresasInstaladora>> GetAllAsync(PostQueryFilter filter);
    }
    
}
