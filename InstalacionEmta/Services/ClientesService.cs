using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
    public class ClientesService: IClienteService
    {
      
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;


            public ClientesService(
                IUnitOfWork unitOfWork,
                IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;

            }

            public async Task<IEnumerable<ClienteDto>> GetAllAsync()
            {
                var clientes = await _unitOfWork.Clientes.GetAllAsync();
                return _mapper.Map<IEnumerable<ClienteDto>>(clientes);
            }

            public async Task<ClienteDto?> GetByIdAsync(int id)
            {
                var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
                if (cliente == null)
                    return null;

                return _mapper.Map<ClienteDto>(cliente);
            }

            public async Task<ClienteDto> AddAsync(ClienteCreateDto dto)
            {
                var existe = await _unitOfWork.Clientes.GetByNombresAsync(dto.Nombres);

                var cliente = _mapper.Map<Cliente>(dto);



                await _unitOfWork.Clientes.AddAsync(cliente);
                await _unitOfWork.SaveChangesAsync();

                return _mapper.Map<ClienteDto>(cliente);
            }


            public async Task<bool> UpdateAsync(int id, ClienteUpdateDto dto)
            {
                if (id != dto.Id)
                    return false;

                var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
                if (cliente == null)
                    return false;
                cliente.Nombres = dto.Nombres;
                cliente.Apellidos = dto.Apellidos;
                cliente.Ci = dto.Ci;
                cliente.Barrio = dto.Barrio;
                cliente.CodigoPlus = dto.CodigoPlus;
                cliente.Direccion = dto.Direccion;
                cliente.Piso = dto.Piso;
                cliente.Razon_Social = dto.Razon_Social;


            _unitOfWork.Clientes.Update(cliente);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
                if (cliente == null)
                    return false;

                await _unitOfWork.Clientes.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }

            //buscador
            public async Task<ApiResponse<IEnumerable<ClienteDto>>> GetAllAsync(PostQueryFilter filter)
            {
                var clientes = await _unitOfWork.Clientes.GetAllAsync(filter);
                var clientesDto = _mapper.Map<IEnumerable<ClienteDto>>(clientes);

                return new ApiResponse<IEnumerable<ClienteDto>>(clientesDto, clientes.MetaData);
            }
    }
}



