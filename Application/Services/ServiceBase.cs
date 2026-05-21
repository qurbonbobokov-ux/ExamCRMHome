namespace Application.Services;

using Application.Interfaces;
using Application.Models;
using Domain.Constants;
using Domain.Entities;
using Application.Kew;


public abstract class ServiceBase(IUserContext userContext, ICacheService cacheService)
{
    protected IUserContext UserContext { get; } = userContext;
    protected ICacheService CacheService { get; } = cacheService;

    protected bool IsAdmin => string.Equals(UserContext.Role, RoleConstants.Admin, StringComparison.OrdinalIgnoreCase);
    protected bool IsManager => string.Equals(UserContext.Role, RoleConstants.Manager, StringComparison.OrdinalIgnoreCase);
    protected bool IsUser => string.Equals(UserContext.Role, RoleConstants.User, StringComparison.OrdinalIgnoreCase);

    protected static PagedResponse<TDestination> ToPaged<TSource, TDestination>(
        PagedResponse<TSource> source,
        Func<TSource, TDestination> map) =>
        new()
        {
            Items = source.Items.Select(map).ToList(),
            PageNumber = source.PageNumber,
            PageSize = source.PageSize,
            TotalCount = source.TotalCount,
            TotalPages = source.TotalPages
        };

    protected static PagedResponse<T> ToPaged<T>(IEnumerable<T> source, PaginationParams pagination)
    {
        var materialized = source.ToList();
        var totalCount = materialized.Count;
        var items = materialized
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        return new PagedResponse<T>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    protected async Task<int?> GetCurrentManagerIdAsync(IManagerRepository managerRepository, CancellationToken cancellationToken)
    {
        if (!IsManager || !UserContext.UserId.HasValue)
        {
            return null;
        }

        var manager = await managerRepository.GetByApplicationUserIdAsync(UserContext.UserId.Value, cancellationToken);
        return manager?.Id;
    }

    protected async Task<bool> CanAccessProjectAsync(
        int projectId,
        IHouseProjectRepository projectRepository,
        IManagerRepository managerRepository,
        bool writeAccess,
        CancellationToken cancellationToken)
    {
        if (IsAdmin)
        {
            return true;
        }

        if (IsManager)
        {
            var managerId = await GetCurrentManagerIdAsync(managerRepository, cancellationToken);
            return managerId.HasValue &&
                   await projectRepository.IsManagerAssignedAsync(projectId, managerId.Value, cancellationToken);
        }

        if (IsUser && !writeAccess && !string.IsNullOrWhiteSpace(UserContext.Email))
        {
            var project = await projectRepository.GetDetailsByIdAsync(projectId, null, UserContext.Email, cancellationToken);
            return project is not null;
        }

        return false;
    }

    protected async Task<List<T>> FilterAccessibleAsync<T>(
        IEnumerable<T> entities,
        Func<T, int> projectIdSelector,
        IHouseProjectRepository projectRepository,
        IManagerRepository managerRepository,
        bool writeAccess,
        CancellationToken cancellationToken)
    {
        var result = new List<T>();

        foreach (var entity in entities)
        {
            if (await CanAccessProjectAsync(projectIdSelector(entity), projectRepository, managerRepository, writeAccess, cancellationToken))
            {
                result.Add(entity);
            }
        }

        return result;
    }

    protected async Task<int> GetVersionAsync(string key)
    {
        var version = await CacheService.GetAsync<int>(key);
        return version <= 0 ? 1 : version;
    }

    protected async Task IncrementVersionAsync(string key)
    {
        var currentVersion = await GetVersionAsync(key);
        await CacheService.SetAsync(key, currentVersion + 1, TimeSpan.FromDays(30));
    }

    protected async Task InvalidateProjectRelatedCachesAsync()
    {
        await IncrementVersionAsync(CacheKeys.ProjectsVersionKey);
        await IncrementVersionAsync(CacheKeys.ProjectDetailsVersionKey);
        await IncrementVersionAsync(CacheKeys.DashboardVersionKey);
    }

    protected async Task InvalidateClientRelatedCachesAsync()
    {
        await IncrementVersionAsync(CacheKeys.ClientsVersionKey);
        await InvalidateProjectRelatedCachesAsync();
    }
}
