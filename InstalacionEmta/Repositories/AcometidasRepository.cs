using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{
    public class AcometidaRepository : GenericRepository<Acometida>, IAcometidaRepository
    {
        public AcometidaRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Acometida?> GetByIdInstalacioneslAsync(int idInstalaciones)
        {
            return await _context.Acometidas
            .FirstOrDefaultAsync(x => x.Id_Instalaciones == idInstalaciones && x.Borrado == false);

        }

        ///buscador

        public async Task<PagedList<Acometida>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                // Intentar convertir a fecha
                if (DateTime.TryParse(filter.Buscar, out var fecha))
                {
                    query = query.Where(x =>
                        (x.Fecha_Solicitud.HasValue && x.Fecha_Solicitud.Value.Date == fecha.Date) ||
                        (x.Fecha_Ejecucion.HasValue && x.Fecha_Ejecucion    .Value.Date == fecha.Date)
                    );
                }
                // Si no es fecha → no filtra nada (opcional)
            }

            query = query.OrderByDescending(x => x.Fecha_Solicitud);

            return await PagedList<Acometida>.CreateAsync(
                query,
                filter.PageNumber,
                filter.PageSize
            );
        }
    }

}
