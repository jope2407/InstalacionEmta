using InstalacionEmta.Data;
using InstalacionEmta.Interfaces;
using Microsoft.AspNetCore.Authentication;

namespace InstalacionEmta.Repositories
{
    
        public class UnitOfWork : IUnitOfWork
        {
            private readonly InstalacionesEmtaContext _context;
            private IUsuarioRepository? _usuarioRepository;
            public UnitOfWork(InstalacionesEmtaContext context)
            {
                _context = context;
            }
            public IUsuarioRepository Usuarios
            => _usuarioRepository ??= new UsuarioRepository(_context);
            public async Task<int> SaveChangesAsync()
            {
                return await _context.SaveChangesAsync();
            }
            public void Dispose()
            {
                _context.Dispose();
            }
        }

    
}
