using AutoMapper;
using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;

namespace InstalacionEmta.Services
{
    public class AcometidaService: IAcometidaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public AcometidaService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<AcometidasDto>> GetAllAsync()
        {
            var acometida = await _unitOfWork.Acometida.GetAllAsync();
            return _mapper.Map<IEnumerable<AcometidasDto>>(acometida);
        }

        public async Task<AcometidasDto?> GetByIdAsync(int id)
        {
            var acometida = await _unitOfWork.Acometida.GetByIdAsync(id);
            if (acometida == null)
                return null;

            return _mapper.Map<AcometidasDto>(acometida);
        }

        public async Task<AcometidasDto> AddAsync(AcometidasCreateDto dto)
        {
            var existe = await _unitOfWork.Acometida.GetByIdInstalacioneslAsync(dto.Id_Instalaciones);

            // Opcional: validar si ya existe una acometida para esa instalación
            // if (existe != null)
            //     throw new Exception("Ya existe una acometida para esta instalación.");

            string rutaArchivo = string.Empty;

            if (dto.Documento != null && dto.Documento.Length > 0)
            {
                // Nombre único para el archivo
                var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(dto.Documento.FileName);

                // Carpeta donde se guardará
                var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Acometidas");

                if (!Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }

                var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await dto.Documento.CopyToAsync(stream);
                }

                // Ruta que se guardará en la base de datos
                rutaArchivo = "/Uploads/Acometidas/" + nombreArchivo;
            }

            var acometida = _mapper.Map<Acometida>(dto);

            acometida.Subir_Archivo = rutaArchivo;

            await _unitOfWork.Acometida.AddAsync(acometida);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AcometidasDto>(acometida);
        }

        public async Task<bool> UpdateAsync(int id, AcometidasUpdateDto dto)
        {
            
         

            var acometida = await _unitOfWork.Acometida.GetByIdAsync(id);
            if (acometida == null)
                return false;

            acometida.Fecha_Solicitud = dto.FechaSolicitud;
            acometida.Fecha_Ejecucion = dto.FechaEjecucion;
            acometida.Subir_Archivo = dto.SubirArchivo;
            acometida.Imprimir = dto.Imprimir;



            _unitOfWork.Acometida.Update(acometida);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var acometida = await _unitOfWork.Acometida.GetByIdAsync(id);
            if (acometida == null)
                return false;

            await _unitOfWork.Acometida.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<ApiResponse<IEnumerable<AcometidasDto>>> GetAllAsync(PostQueryFilter filter)
        {
            var acometidas = await _unitOfWork.Acometida.GetAllAsync(filter);
            var acometidasDto = _mapper.Map<IEnumerable<AcometidasDto>>(acometidas);

            return new ApiResponse<IEnumerable<AcometidasDto>>(acometidasDto, acometidas.MetaData);
        }
    }
}

