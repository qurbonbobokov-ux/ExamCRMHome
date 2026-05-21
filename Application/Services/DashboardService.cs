using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Application.Responce;
namespace Application.Services;

public class DashboardService(
    IDashboardRepository dashboardRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IDashboardService
{
    public async Task<ApiResponse<DashboardStatsDto>> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<DashboardStatsDto>.Fail("Access denied.", 403);
        }

        var version = await GetVersionAsync(CacheKeys.DashboardVersionKey);
        var cacheKey = CacheKeys.DashboardStats(version);
        var cached = await CacheService.GetAsync<DashboardStatsDto>(cacheKey);
        if (cached is not null)
        {
            return ApiResponse<DashboardStatsDto>.Ok(cached, "Dashboard statistics retrieved from cache.");
        }

        var stats = await dashboardRepository.GetStatsAsync(cancellationToken);
        await CacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(2));
        return ApiResponse<DashboardStatsDto>.Ok(stats, "Dashboard statistics retrieved successfully.");
    }

    public async Task WarmUpAsync(CancellationToken cancellationToken = default)
    {
        var version = await GetVersionAsync(CacheKeys.DashboardVersionKey);
        var cacheKey = CacheKeys.DashboardStats(version);
        var stats = await dashboardRepository.GetStatsAsync(cancellationToken);
        await CacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(2));
    }
}
