using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Models;

namespace InstalacionEmta.Mapping
{
    
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<Usuario, UsuarioDto>();
                CreateMap<UsuarioCreateDto, Usuario>();
                CreateMap<UsuarioUpdateDto, Usuario>();
            }
        }
    
}
