
using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{

    public class TecnicoService : ITecnicoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        

        public TecnicoService(
            IUnitOfWork unitOfWork,
            IMapper mapper
            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            
        }

        public async Task<IEnumerable<TecnicoDto>> GetAllAsync()
        {
            var tecnicos = await _unitOfWork.Tecnicos.GetAllAsync();
            return _mapper.Map<IEnumerable<TecnicoDto>>(tecnicos);
        }

        public async Task<TecnicoDto?> GetByIdAsync(int id)
        {
            var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id);
            if (tecnico == null)
                return null;

            return _mapper.Map<TecnicoDto>(tecnico);
        }

        public async Task<TecnicoDto> AddAsync(TecnicoCreateDto dto)
        {
            var existe = await _unitOfWork.Tecnicos.GetByNombrelAsync(dto.Nombre);
            
            var tecnico = _mapper.Map<Tecnico>(dto);

           

            await _unitOfWork.Tecnicos.AddAsync(tecnico);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TecnicoDto>(tecnico);
        }

        public async Task<bool> UpdateAsync(int id, TecnicoUpdateDto dto)
        {
            if (id != dto.Id)
                return false;

            var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id);
            if (tecnico == null)
                return false;

            tecnico.Nombre = dto.Nombre;
            tecnico.Apellido = dto.Apellido;
            tecnico.Telefono = dto.Telefono;
            tecnico.Especialidad = dto.Especialidad;

            
            _unitOfWork.Tecnicos.Update(tecnico);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tecnico= await _unitOfWork.Tecnicos.GetByIdAsync(id);
            if (tecnico == null)
                return false;

            await _unitOfWork.Tecnicos.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        //buscador

        public async Task<ApiResponse<IEnumerable<TecnicoDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var tecnicos = await _unitOfWork.Tecnicos.GetAllAsync(filter);
            var tecnicosDto = _mapper.Map<IEnumerable<TecnicoDto>>(tecnicos);

            return new ApiResponse<IEnumerable<TecnicoDto>>(tecnicosDto, tecnicos.MetaData);
        }



    }
}
