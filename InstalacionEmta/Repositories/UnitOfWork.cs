using InstalacionEmta.Data;
using InstalacionEmta.Interfaces;
using Microsoft.AspNetCore.Authentication;

namespace InstalacionEmta.Repositories
{
    
        public class UnitOfWork : IUnitOfWork
        {
            private readonly InstalacionesEmtaContext _context;
            private IUsuarioRepository? _usuarioRepository;
            private ITecnicoRepository? _tecnicoRepository;
            private IinstalacionTecnicoRepository? _iInstalacionTecnicoRepository;
            private IinstalacionRepository? _iInstalacionRepository;
            private IEmpsesasInstaladorasRepository? _iEmpsesasInstaladorasRepository;
            private ICheckListRepository? _iCheckListRepository;
            private ICategoriaRepository? _iCategoriatRepository;
            private IAcometidaRepository? _iAcometidaRepository;
            private IClienteRepository? _iClientesRepository;

        public UnitOfWork(InstalacionesEmtaContext context)
            {
                _context = context;
            }
            public IUsuarioRepository Usuarios
            => _usuarioRepository ??= new UsuarioRepository(_context);
            public ITecnicoRepository Tecnicos
            => _tecnicoRepository ??= new TecnicoRepository(_context);

            public IinstalacionTecnicoRepository InstalacionesTecnicos
             => _iInstalacionTecnicoRepository ??= new InstalacionTecnicoRepository(_context);

            public IinstalacionRepository Instalaciones
            => _iInstalacionRepository ??= new InstalacionesRepository(_context);

            public IEmpsesasInstaladorasRepository EmpresasInstaladora
             => _iEmpsesasInstaladorasRepository ??= new EmpresaInstaladoraRepository(_context);
             public ICheckListRepository CheckList
             => _iCheckListRepository ??= new CheckListRepository(_context);

             public ICategoriaRepository Categoria
             => _iCategoriatRepository ??= new CategoriaRepository(_context);
             
             public IAcometidaRepository Acometida
             => _iAcometidaRepository ??= new AcometidaRepository(_context);

             public IClienteRepository Clientes
             => _iClientesRepository ??= new ClienteRepository(_context);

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
