using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InstalacionEmta.Repositories
{
    
    public class EmpresaInstaladoraRepository : GenericRepository<EmpresasInstaladora>, IEmpsesasInstaladorasRepository
    {
        public EmpresaInstaladoraRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<EmpresasInstaladora?> GetByNombreAsync(string nombre)
        {
            return await _context.EmpresasInstaladoras
            .FirstOrDefaultAsync(x => x.Nombre == nombre && x.Borrado == false);

        }

        ///usuariobuscador
        public async Task<PagedList<EmpresasInstaladora>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                    x.Nombre.ToLower().Contains(buscar) 
                 


                );
            }

            return await PagedList<EmpresasInstaladora>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }

       
    }
}
