using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace InstalacionEmta.Interfaces
{
    public interface ICheckListRepository : IGenericRepository<CheckList>
    {
        Task<CheckList?> GetByIdInstalacioneslAsync(int idInstalaciones);
        Task<PagedList<CheckList>> GetAllAsync(PostQueryFilter filter);

        Task AddAsync(CheckList checklist);

        Task<bool> AnyAsync(Expression<Func<CheckList, bool>> predicate);
    }
    
}
