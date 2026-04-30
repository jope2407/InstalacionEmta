using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;

namespace InstalacionEmta.Interfaces
{
    public interface IinstalacionTecnicoService
    {
        Task<IEnumerable<InstalacionTecnicoDto>> GetAllAsync();
        Task<InstalacionTecnicoDto?> GetByIdAsync(int id);
        Task<InstalacionTecnicoDto> AddAsync(InstalacionTecnicoCreateDto dto);
        Task<bool> UpdateAsync(int id, InstalacionTecnicoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<InstalacionTecnicoDto>>> GetAllAsync(PostQueryFilter filter);
    }
}
