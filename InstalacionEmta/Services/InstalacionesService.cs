using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
    public class InstalacionesService : IinstalacionesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        

        public InstalacionesService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            
        }

        public async Task<IEnumerable<InstalacionesDto>> GetAllAsync()
        {
            var instalaciones = await _unitOfWork.Instalaciones.GetAllAsync();
            return _mapper.Map<IEnumerable<InstalacionesDto>>(instalaciones);
        }

        public async Task<InstalacionesDto?> GetByIdAsync(int id)
        {
            var instalaciones = await _unitOfWork.Instalaciones.GetByIdAsync(id);
            if (instalaciones == null)
                return null;

            return _mapper.Map<InstalacionesDto>(instalaciones);
        }

        public async Task<InstalacionesDto> AddAsync(InstalacionesCreateDto dto)
        {
            var existe = await _unitOfWork.Instalaciones.GetByNumeroInstalacionAsync(dto.NumeroInstalacion);

            var instalaciones = _mapper.Map<Instalaciones>(dto);



            await _unitOfWork.Instalaciones.AddAsync(instalaciones);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InstalacionesDto>(instalaciones);
        }


        public async Task<bool> UpdateAsync(int id, InstalacionesUpdateDto dto)
        {
            if (id != dto.Id)
                return false;

            var instalaciones = await _unitOfWork.Instalaciones.GetByIdAsync(id);
            if (instalaciones == null)
                return false;
            instalaciones.NumeroInstalacion = dto.NumeroInstalacion;
            instalaciones.Nombres = dto.Nombres;
            instalaciones.Ci = dto.Ci;
            instalaciones.Barrio = dto.Barrio;
            instalaciones.CodigoPlus = dto.CodigoPlus;
            instalaciones.Direccion = dto.Direccion;
            instalaciones.Piso = dto.Piso;
            instalaciones.RazonSocial = dto.RazonSocial;
            instalaciones.FechaIngreso = dto.FechaIngreso;
            instalaciones.Estado = dto.Estado;


            _unitOfWork.Instalaciones.Update(instalaciones);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var instalaciones = await _unitOfWork.Instalaciones.GetByIdAsync(id);
            if (instalaciones == null)
                return false;

            await _unitOfWork.Instalaciones.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        //buscador
        public async Task<ApiResponse<IEnumerable<InstalacionesDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var instalacion = await _unitOfWork.Instalaciones.GetAllAsync(filter);
            var instalacionDto = _mapper.Map<IEnumerable<InstalacionesDto>>(instalacion);

            return new ApiResponse<IEnumerable<InstalacionesDto>>(instalacionDto, instalacion.MetaData);
        }
    }
}
