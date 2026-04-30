using InstalacionEmta.Data;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Repositories
{

    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(InstalacionesEmtaContext context) : base(context)
        {
        }

        public async Task<Usuario?> GetByEmailAsync(string correo)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Correo == correo && x.Borrado == false);
        }

        ///usuariobuscador
        public async Task<PagedList<Usuario>> GetAllAsync(PostQueryFilter filter)
        {
            var query = GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Buscar))
            {
                var buscar = filter.Buscar.ToLower();

                query = query.Where(x =>
                    x.Nombre.ToLower().Contains(buscar) ||
                    x.Apellido.ToLower().Contains(buscar) ||
                    x.Carnet.ToLower().Contains(buscar));
            }

            return await PagedList<Usuario>.CreateAsync(query, filter.PageNumber, filter.PageSize);
        }

    }



}


