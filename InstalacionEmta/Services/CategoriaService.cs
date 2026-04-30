using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
    
    public class CategoriaService : ICategoriaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public CategoriaService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var categoria = await _unitOfWork.Categoria.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoriaDto>>(categoria);
        }

        public async Task<CategoriaDto?> GetByIdAsync(int id)
        {
            var categoria = await _unitOfWork.Categoria.GetByIdAsync(id);
            if (categoria == null)
                return null;

            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<CategoriaDto> AddAsync(CategoriaCreateDto dto)
        {
            var existe = await _unitOfWork.Categoria.GetByNombrelAsync(dto.Nombre);

            var categoria = _mapper.Map<Categoria>(dto);



            await _unitOfWork.Categoria.AddAsync(categoria);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<bool> UpdateAsync(int id, CategoriaUpdateDto dto)
        {
            if (id != dto.Id)
                return false;

            var categoria = await _unitOfWork.Categoria.GetByIdAsync(id);
            if (categoria == null)
                return false;

            categoria.Nombre = dto.Nombre;
            categoria.Descripcion = dto.Descripcion;
            


            _unitOfWork.Categoria.Update(categoria);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _unitOfWork.Categoria.GetByIdAsync(id);
            if (categoria == null)
                return false;

            await _unitOfWork.Categoria.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }


        //buscador

        //buscador

        public async Task<ApiResponse<IEnumerable<CategoriaDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var tecnicos = await _unitOfWork.Categoria.GetAllAsync(filter);
            var tecnicosDto = _mapper.Map<IEnumerable<CategoriaDto>>(tecnicos);

            return new ApiResponse<IEnumerable<CategoriaDto>>(tecnicosDto, tecnicos.MetaData);
        }

    }
}
