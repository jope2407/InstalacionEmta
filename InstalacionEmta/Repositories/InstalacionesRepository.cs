using InstalacionEmta.Data;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Data;

namespace InstalacionEmta.Repositories
{
    public class InstalacionesRepository : GenericRepository<Instalaciones>, IinstalacionRepository
    {
        public InstalacionesRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Instalaciones?> GetByNumeroInstalacionAsync(string numeroInstalacion)
        {
            return await _context.Instalaciones
            .FirstOrDefaultAsync(x => x.NumeroInstalacion == numeroInstalacion && x.Borrado == false);

        }


        ///usuariobuscador
        public async Task<PagedList<Instalaciones>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>

                   
                    x.Nombres.ToLower().Contains(buscar) ||
                    x.Ci.ToLower().Contains(buscar)
                );
            }

            return await PagedList<Instalaciones>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }
    }
}
