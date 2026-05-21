using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public int? UserId
    {
        get
        {
            var userId = httpContextAccessor.HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(userId, out var parsedUserId)
                ? parsedUserId
                : null;
        }
    }

    public string? UserName => httpContextAccessor.HttpContext?
        .User?
        .FindFirstValue(ClaimTypes.Name);

    public string? Email => httpContextAccessor.HttpContext?
        .User?
        .FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated => httpContextAccessor.HttpContext?
        .User?
        .Identity?
        .IsAuthenticated ?? false;
}
