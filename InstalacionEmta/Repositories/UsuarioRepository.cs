using InstalacionEmta.Data;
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

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Correo == email && x.Borrado == false);
        }
    }



}


