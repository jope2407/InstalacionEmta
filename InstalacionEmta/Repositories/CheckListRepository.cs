using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InstalacionEmta.Repositories
{
   
    public class CheckListRepository : GenericRepository<CheckList>, ICheckListRepository
    {
        public CheckListRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<CheckList?> GetByIdInstalacioneslAsync(int id_Instalaciones)
        {
            return await _context.CheckLists
            .FirstOrDefaultAsync(x => x.Id_Instalaciones == id_Instalaciones && x.Borrado == false);

        }

        //buscador
        public async Task<PagedList<CheckList>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                if (int.TryParse(filter.Buscar, out int idBusqueda))
                {
                    query = query.Where(x => x.Id_Instalaciones == idBusqueda);
                }
            }

            return await PagedList<CheckList>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }

        public async Task<bool> AnyAsync(Expression<Func<CheckList, bool>> predicate)
        {
            return await _context.CheckLists.AnyAsync(predicate);
        }

    }
}
