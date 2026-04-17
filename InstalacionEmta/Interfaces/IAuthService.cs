using InstalacionEmta.Dtos;

namespace InstalacionEmta.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }

}
