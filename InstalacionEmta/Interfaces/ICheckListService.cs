using InstalacionEmta.Dtos;
using InstalacionEmta.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace InstalacionEmta.Interfaces
{
    public interface ICheckListService
    {
        Task<IEnumerable<CheckListDto>> GetAllAsync();
        Task<CheckListDto?> GetByIdAsync(int id);
        Task<CheckListDto> AddAsync(CheckListCreateDto dto);
        Task<bool> UpdateAsync(int id, CheckListUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<CheckListDto>>> GetAllAsync(PostQueryFilter filter);
    }
}
