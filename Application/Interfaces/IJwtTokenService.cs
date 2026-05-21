using Application.DTOs.Auth;
using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(ApplicationUser user, IList<string> roles);
}
