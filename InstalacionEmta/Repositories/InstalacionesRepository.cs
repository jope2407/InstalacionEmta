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
            .FirstOrDefaultAsync(x => x.Numero_Instalacion == numeroInstalacion && x.Borrado == false);

        }


        ///usuariobuscador
        public async Task<PagedList<Instalaciones>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>

                   
                    x.Numero_Instalacion.ToString().ToLower().Contains(buscar) 
                );
            }

            return await PagedList<Instalaciones>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }

        public async Task<IEnumerable<Instalaciones>> ContarPorRangoAsync(DateTime desde, DateTime hasta)
        {
            return _context.Instalaciones
                .Where(x => x.Fecha_Ingreso.Date >= desde.Date &&
                            x.Fecha_Ingreso.Date <= hasta.Date).
                            Include(x=> x.IdClienteNavigation).
                            Include(x=> x.IdCategoriasNavigation).
                            Include(x=> x.IdEmpresasNavigation).
                            Include(x=> x.IdUsuariosNavigation);
               
        }
    }
}
