using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;
using Microsoft.AspNetCore.Mvc;

namespace InstalacionEmta.Interfaces
{
    public interface ICheckListRepository : IGenericRepository<CheckList>
    {
        Task<CheckList?> GetByIdInstalacioneslAsync(int idInstalaciones);
        Task<PagedList<CheckList>> GetAllAsync(PostQueryFilter filter);
    }
    
}
