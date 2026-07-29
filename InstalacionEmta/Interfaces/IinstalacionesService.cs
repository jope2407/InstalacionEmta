using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IinstalacionesService
    {
        Task<IEnumerable<InstalacionesDto>> GetAllAsync();
        Task<InstalacionesDto?> GetByIdAsync(int id);
        Task<InstalacionesDto> AddAsync(InstalacionesCreateDto dto);
        Task<bool> UpdateAsync(int id, InstalacionesUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<InstalacionesDto>>> GetAllAsync(PostQueryFilter filter);
        Task<IEnumerable<InstalacionReporteDto>> ContarPorRangoAsync(DateTime desde, DateTime hasta);



    }
}
