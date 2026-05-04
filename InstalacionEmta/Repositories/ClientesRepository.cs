using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByNombresAsync(string nombres)
        {
            return await _context.Clientes
            .FirstOrDefaultAsync(x => x.Nombres == nombres && x.Borrado == false);

        }

        ///buscador

        public async Task<PagedList<Cliente>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                    x.Nombres.ToLower().Contains(buscar)
              
                  );
            }

            return await PagedList<Cliente>.CreateAsync(query, filter.PageNumber, filter.PageSize);

        }



    }
}
