using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{
   
    public class CategoriaRepository : GenericRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Categoria?> GetByNombrelAsync(string nombre)
        {
            return await _context.Categorias
            .FirstOrDefaultAsync(x => x.Nombre == nombre && x.Borrado == false);

        }

        ///buscador

        public async Task<PagedList<Categoria>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                    x.Nombre.ToLower().Contains(buscar));
            }

            return await PagedList<Categoria>.CreateAsync(query, filter.PageNumber, filter.PageSize);

        }


    }
}
