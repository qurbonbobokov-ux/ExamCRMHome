using Application.Interfaces;
using Application.Models;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ClientRepository(ApplicationDbContext context)
    : GenericRepository<Client>(context), IClientRepository
{
    public async Task<PagedResponse<Client>> GetPagedAsync(
        PaginationParams pagination,
        ClientFilter filter,
        string? emailRestriction,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Client>()
            .Where(client => !client.IsDeleted);

        if (!string.IsNullOrWhiteSpace(emailRestriction))
        {
            query = query.Where(client => client.Email == emailRestriction);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(client => client.Status == filter.Status.Value);
        }

        if (filter.CreatedDateFrom.HasValue)
        {
            query = query.Where(client => client.CreatedAt >= filter.CreatedDateFrom.Value);
        }

        if (filter.CreatedDateTo.HasValue)
        {
            query = query.Where(client => client.CreatedAt <= filter.CreatedDateTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.Trim();

            query = query.Where(client =>
                EF.Functions.ILike(client.FullName, $"%{search}%") ||
                (client.Email != null && EF.Functions.ILike(client.Email, $"%{search}%")) ||
                EF.Functions.ILike(client.Phone, $"%{search}%"));
        }

        query = pagination.SortBy?.Trim().ToLowerInvariant() switch
        {
            "fullname" => pagination.IsDescending
                ? query.OrderByDescending(client => client.FullName)
                : query.OrderBy(client => client.FullName),
            "email" => pagination.IsDescending
                ? query.OrderByDescending(client => client.Email)
                : query.OrderBy(client => client.Email),
            "status" => pagination.IsDescending
                ? query.OrderByDescending(client => client.Status)
                : query.OrderBy(client => client.Status),
            "createdat" => pagination.IsDescending
                ? query.OrderByDescending(client => client.CreatedAt)
                : query.OrderBy(client => client.CreatedAt),
            _ => pagination.IsDescending
                ? query.OrderByDescending(client => client.Id)
                : query.OrderBy(client => client.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Client>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }
}
