using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface IAcometidaService
    {
        Task<IEnumerable<AcometidasDto>> GetAllAsync();
        Task<AcometidasDto?> GetByIdAsync(int id);
        Task<AcometidasDto> AddAsync(AcometidasCreateDto dto);
        Task<bool> UpdateAsync(int id, AcometidasUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<AcometidasDto>>> GetAllAsync(PostQueryFilter filter);
    }
}
