using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{
    public class TecnicoRepository : GenericRepository<Tecnico>, ITecnicoRepository
    {
        public TecnicoRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Tecnico?> GetByNombrelAsync(string nombre)
        {
            return await _context.Tecnicos
            .FirstOrDefaultAsync(x => x.Nombre == nombre && x.Borrado == false);

        }

        ///buscador

        public async Task<PagedList<Tecnico>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                    x.Nombre.ToLower().Contains(buscar) ||
                    x.Apellido.ToLower().Contains(buscar) 
                  );
            }

            return await PagedList<Tecnico>.CreateAsync(query, filter.PageNumber, filter.PageSize);

        }
       


    }
}