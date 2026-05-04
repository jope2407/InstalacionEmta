using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
    
    public class InstalacionTecnicoService : IinstalacionTecnicoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public InstalacionTecnicoService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<InstalacionTecnicoDto>> GetAllAsync()
        {
            var instalacionTecnico = await _unitOfWork.InstalacionesTecnicos.GetAllAsync();
            return _mapper.Map<IEnumerable<InstalacionTecnicoDto>>(instalacionTecnico);
        }

        public async Task<InstalacionTecnicoDto?> GetByIdAsync(int id)
        {
            var instalacionTecnico = await _unitOfWork.InstalacionesTecnicos.GetByIdAsync(id);
            if (instalacionTecnico == null)
                return null;

            return _mapper.Map<InstalacionTecnicoDto>(instalacionTecnico);
        }

        public async Task<InstalacionTecnicoDto> AddAsync(InstalacionTecnicoCreateDto dto)
        {
           

            var instalacionTecnico = _mapper.Map<InstalacionesTecnicos>(dto);



            await _unitOfWork.InstalacionesTecnicos.AddAsync(instalacionTecnico);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InstalacionTecnicoDto>(instalacionTecnico);
        }

       
        public async Task<bool> UpdateAsync(int id, InstalacionTecnicoUpdateDto dto)
        {
            

            var instalacionTecnico = await _unitOfWork.InstalacionesTecnicos.GetByIdAsync(id);
            if (instalacionTecnico == null)
                return false;

            instalacionTecnico.Tipo_Tecnico = dto.Tipo_Tecnico;
           

            _unitOfWork.InstalacionesTecnicos.Update(instalacionTecnico);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var instalacionTecnico = await _unitOfWork.InstalacionesTecnicos.GetByIdAsync(id);
            if (instalacionTecnico == null)
                return false;

            await _unitOfWork.InstalacionesTecnicos.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        //buscador
        public async Task<ApiResponse<IEnumerable<InstalacionTecnicoDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var instalacionTecnicos = await _unitOfWork.InstalacionesTecnicos.GetAllAsync(filter);
            var instalacionTecnicosDto = _mapper.Map<IEnumerable<InstalacionTecnicoDto>>(instalacionTecnicos);

            return new ApiResponse<IEnumerable<InstalacionTecnicoDto>>(instalacionTecnicosDto, instalacionTecnicos.MetaData);
        }

      


    }
}
