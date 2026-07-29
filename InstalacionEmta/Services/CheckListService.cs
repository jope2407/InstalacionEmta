using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
   
    public class CheckListService : ICheckListService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public CheckListService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<CheckListDto>> GetAllAsync()
        {
            var checkList = await _unitOfWork.CheckList.GetAllAsync();
            return _mapper.Map<IEnumerable<CheckListDto>>(checkList);
        }

        public async Task<CheckListDto?> GetByIdAsync(int id)
        {
            var checkList = await _unitOfWork.CheckList.GetByIdAsync(id);
            if (checkList == null)
                return null;

            return _mapper.Map<CheckListDto>(checkList);
        }

        public async Task<CheckListDto> AddAsync(CheckListCreateDto dto)
        {
            var existe = await _unitOfWork.CheckList.GetByIdInstalacioneslAsync(dto.Id_Instalaciones);

            var checkList = _mapper.Map<CheckList>(dto);



            await _unitOfWork.CheckList.AddAsync(checkList);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CheckListDto>(checkList);
        }

        public async Task<bool> UpdateAsync(int id, CheckListUpdateDto dto)
        {
            if (id != dto.Id)
                return false;

            var checkList = await _unitOfWork.CheckList.GetByIdAsync(id);
            if (checkList == null)
                return false;

            checkList.Confirmacion = dto.Confirmacion;
            checkList.Observacion = dto.Observacion;
            


            _unitOfWork.CheckList.Update(checkList);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var checkList = await _unitOfWork.CheckList.GetByIdAsync(id);
            if (checkList == null)
                return false;

            await _unitOfWork.CheckList.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        //buscador
        public async Task<ApiResponse<IEnumerable<CheckListDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var checkLists = await _unitOfWork.CheckList.GetAllAsync(filter);
            var checkListDto = _mapper.Map<IEnumerable<CheckListDto>>(checkLists);

            return new ApiResponse<IEnumerable<CheckListDto>>(checkListDto, checkLists.MetaData);
        }

        // INSTALACION 

        public async Task CrearAsync(CheckListDto dto)
        {
            // 🔥 VALIDACIÓN (AQUÍ VA)
            var existe = await _unitOfWork.CheckList
                .AnyAsync(x => x.Id_Instalaciones == dto.Id_Instalaciones);

            if (existe)
            {
                throw new Exception("Ya existe checklist para esta instalación");
            }

            // 🔥 CREACIÓN
            var checklist = new CheckList
            {
                Confirmacion = dto.Confirmacion,
                Observacion = dto.Observacion,
                Id_Instalaciones = dto.Id_Instalaciones,
                Id_Usuarios = dto.Id_Usuarios,
                FechaRegistro = DateTime.Now
            };

            await _unitOfWork.CheckList.AddAsync(checklist);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
