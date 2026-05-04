using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
   
    public class EmpresaInstaladoraService : IEmpresaInstaladoraService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
       

        public EmpresaInstaladoraService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
          
        }

        public async Task<IEnumerable<EmpresaInstaladoraDto>> GetAllAsync()
        {
            var empresaInstaladora = await _unitOfWork.EmpresasInstaladora.GetAllAsync();
            return _mapper.Map<IEnumerable<EmpresaInstaladoraDto>>(empresaInstaladora);
        }

        public async Task<EmpresaInstaladoraDto?> GetByIdAsync(int id)
        {
            var empresaInstaladora = await _unitOfWork.EmpresasInstaladora.GetByIdAsync(id);
            if (empresaInstaladora == null)
                return null;

            return _mapper.Map<EmpresaInstaladoraDto>(empresaInstaladora);
        }

        public async Task<EmpresaInstaladoraDto> AddAsync(EmpresaInstaladoraCreateDto dto)
        {
            var existe = await _unitOfWork.EmpresasInstaladora.GetByNombreAsync(dto.Nombre);

            var empresaInstaladora = _mapper.Map<EmpresasInstaladora>(dto);



            await _unitOfWork.EmpresasInstaladora.AddAsync(empresaInstaladora);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<EmpresaInstaladoraDto>(empresaInstaladora);
        }

        public async Task<bool> UpdateAsync(int id, EmpresaInstaladoraUpdateDto dto)
        {
            if (id != dto.Id)
                return false;

            var empresaInstaladora = await _unitOfWork.EmpresasInstaladora.GetByIdAsync(id);
            if (empresaInstaladora == null)
                return false;

            empresaInstaladora.Nombre = dto.Nombre;
            empresaInstaladora.Razon_Social = dto.Razon_Social;
            empresaInstaladora.Telefono = dto.Telefono;
           


            _unitOfWork.EmpresasInstaladora.Update(empresaInstaladora);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var empresaInstaladora = await _unitOfWork.EmpresasInstaladora.GetByIdAsync(id);
            if (empresaInstaladora == null)
                return false;

            await _unitOfWork.EmpresasInstaladora.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        //buscador
        public async Task<ApiResponse<IEnumerable<EmpresaInstaladoraDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var empresasInstaladora = await _unitOfWork.EmpresasInstaladora.GetAllAsync(filter);
            var empresasInstaladoraDto = _mapper.Map<IEnumerable<EmpresaInstaladoraDto>>(empresasInstaladora);

            return new ApiResponse<IEnumerable<EmpresaInstaladoraDto>>(empresasInstaladoraDto, empresasInstaladora.MetaData);
        }

    }
}
