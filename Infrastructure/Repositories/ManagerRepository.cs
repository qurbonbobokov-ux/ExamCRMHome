using Application.Interfaces;
using Application.Models;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ManagerRepository(ApplicationDbContext context)
    : GenericRepository<Manager>(context), IManagerRepository
{
    public override async Task<Manager?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Manager>()
            .Include(manager => manager.ApplicationUser)
            .FirstOrDefaultAsync(
                manager => manager.Id == id && !manager.IsDeleted,
                cancellationToken);
    }

    public async Task<PagedResponse<Manager>> GetPagedAsync(
        PaginationParams pagination,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Manager>()
            .Include(manager => manager.ApplicationUser)
            .Where(manager => !manager.IsDeleted);

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.Trim();
            query = query.Where(manager =>
                EF.Functions.ILike(manager.FullName, $"%{search}%") ||
                EF.Functions.ILike(manager.Email, $"%{search}%") ||
                EF.Functions.ILike(manager.Phone, $"%{search}%") ||
                EF.Functions.ILike(manager.Position, $"%{search}%"));
        }

        query = pagination.SortBy?.Trim().ToLowerInvariant() switch
        {
            "fullname" => pagination.IsDescending ? query.OrderByDescending(x => x.FullName) : query.OrderBy(x => x.FullName),
            "email" => pagination.IsDescending ? query.OrderByDescending(x => x.Email) : query.OrderBy(x => x.Email),
            "position" => pagination.IsDescending ? query.OrderByDescending(x => x.Position) : query.OrderBy(x => x.Position),
            "createdat" => pagination.IsDescending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Manager>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    public async Task<Manager?> GetByApplicationUserIdAsync(
        int applicationUserId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Manager>()
            .Include(manager => manager.ApplicationUser)
            .FirstOrDefaultAsync(
                manager => manager.ApplicationUserId == applicationUserId && !manager.IsDeleted,
                cancellationToken);
    }

    public async Task<Manager?> GetByIdWithUserAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Manager>()
            .Include(manager => manager.ApplicationUser)
            .FirstOrDefaultAsync(
                manager => manager.Id == id && !manager.IsDeleted,
                cancellationToken);
    }
}
