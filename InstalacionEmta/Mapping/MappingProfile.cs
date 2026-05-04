using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Models;

namespace InstalacionEmta.Mapping
{
    
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<Usuario, UsuarioDto>().ReverseMap();
                CreateMap<UsuarioCreateDto, Usuario>().ReverseMap();
                CreateMap<UsuarioUpdateDto, Usuario>().ReverseMap();

                CreateMap<Tecnico, TecnicoDto>().ReverseMap();
                CreateMap<TecnicoCreateDto, Tecnico>().ReverseMap();
                CreateMap<TecnicoUpdateDto, Tecnico>().ReverseMap();

                CreateMap<InstalacionesTecnicos, InstalacionTecnicoDto>().ReverseMap();
                CreateMap<InstalacionTecnicoCreateDto, InstalacionesTecnicos>().ReverseMap();
                CreateMap<InstalacionTecnicoUpdateDto, InstalacionesTecnicos>().ReverseMap();

                CreateMap<Instalaciones, InstalacionesDto>().ReverseMap();
                CreateMap<InstalacionesCreateDto, Instalaciones>().ReverseMap();
                CreateMap<InstalacionesUpdateDto, Instalaciones>().ReverseMap();


                CreateMap<EmpresasInstaladora, EmpresaInstaladoraDto>().ReverseMap();
                CreateMap<EmpresaInstaladoraCreateDto, EmpresasInstaladora>().ReverseMap();
                CreateMap<EmpresaInstaladoraUpdateDto, EmpresasInstaladora>().ReverseMap();

                CreateMap<CheckList, CheckListDto>().ReverseMap();
                CreateMap<CheckListCreateDto, CheckList>().ReverseMap();
                CreateMap<CheckListUpdateDto, CheckList>().ReverseMap();

                CreateMap<Categoria, CategoriaDto>().ReverseMap();
                CreateMap<CategoriaCreateDto, Categoria>().ReverseMap();
                CreateMap<CategoriaUpdateDto, Categoria>().ReverseMap();

                CreateMap<Acometida, AcometidasDto>().ReverseMap();
                CreateMap<AcometidasCreateDto, Acometida>().ReverseMap();
                CreateMap<AcometidasUpdateDto, Acometida>().ReverseMap();

                CreateMap<Cliente, ClienteDto>().ReverseMap();
                CreateMap<ClienteCreateDto, Cliente>().ReverseMap();
                CreateMap<ClienteUpdateDto, Cliente>().ReverseMap();
            }
        }
    
}
