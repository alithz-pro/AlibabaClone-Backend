using AlibabaClone.Application.DTOs.AccountDTOs;

namespace AlibabaClone.WebAPI.Authentication
{
    public interface IJWTGenerator
    {
        string GenerateToken(AuthenticationResponseDTO authenticationResponseDTO);
    }
}
