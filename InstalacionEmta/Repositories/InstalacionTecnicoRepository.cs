using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{
    public class InstalacionTecnicoRepository : GenericRepository<InstalacionesTecnicos>, IinstalacionTecnicoRepository
    {
        public InstalacionTecnicoRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<InstalacionesTecnicos?> GetByTipoTecnicoAsync(string tipoTecnico)
        {
            return await _context.InstalacionesTecnicos
                .FirstOrDefaultAsync(x => x.Tipo_Tecnico == tipoTecnico && x.Borrado == false);
        }

        ///usuariobuscador
        public async Task<PagedList<InstalacionesTecnicos>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                   
                    x.Tipo_Tecnico.ToLower().Contains(buscar));
            }

            return await PagedList<InstalacionesTecnicos>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }


    }

}
