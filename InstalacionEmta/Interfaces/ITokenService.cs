using InstalacionEmta.Dtos;
using InstalacionEmta.Models;

namespace InstalacionEmta.Interfaces
{
    public interface ITokenService
    {
        AuthResponseDto GenerateToken(Usuario usuario);
    }

}
