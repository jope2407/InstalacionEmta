using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;

namespace InstalacionEmta.Interfaces
{
    public interface ITecnicoService
    {
        Task<IEnumerable<TecnicoDto>> GetAllAsync();
        Task<TecnicoDto?> GetByIdAsync(int id);
        Task<TecnicoDto> AddAsync(TecnicoCreateDto dto);
        Task<bool> UpdateAsync(int id, TecnicoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<TecnicoDto>>> GetAllAsync(PostQueryFilter filter);
    }
}
