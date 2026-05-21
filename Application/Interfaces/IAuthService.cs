using Application.DTOs.Auth;
using Application.Responce;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto request, CancellationToken cancellationToken = default);
}
