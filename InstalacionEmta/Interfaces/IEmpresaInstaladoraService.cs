using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;

namespace InstalacionEmta.Interfaces
{
    public interface IEmpresaInstaladoraService
    {
        Task<IEnumerable<EmpresaInstaladoraDto>> GetAllAsync();
        Task<EmpresaInstaladoraDto?> GetByIdAsync(int id);
        Task<EmpresaInstaladoraDto> AddAsync(EmpresaInstaladoraCreateDto dto);
        Task<bool> UpdateAsync(int id, EmpresaInstaladoraUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<EmpresaInstaladoraDto>>> GetAllAsync(PostQueryFilter filter);
    }
}
