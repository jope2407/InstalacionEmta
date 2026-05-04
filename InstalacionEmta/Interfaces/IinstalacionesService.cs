using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;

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
     
    }
}
