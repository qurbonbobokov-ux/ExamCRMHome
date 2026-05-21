using Application.Interfaces;
using Application.Models;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class HouseProjectRepository(ApplicationDbContext context)
    : GenericRepository<HouseProject>(context), IHouseProjectRepository
{
    public override async Task<HouseProject?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await BaseQuery()
            .FirstOrDefaultAsync(project => project.Id == id, cancellationToken);
    }

    public override async Task<List<HouseProject>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await BaseQuery().ToListAsync(cancellationToken);
    }

    public async Task<PagedResponse<HouseProject>> GetPagedAsync(
        PaginationParams pagination,
        HouseProjectFilter filter,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default)
    {
        var query = BaseQuery();

        if (managerRestriction.HasValue)
        {
            query = query.Where(project => project.ManagerId == managerRestriction.Value);
        }

        if (!string.IsNullOrWhiteSpace(userEmailRestriction))
        {
            query = query.Where(project => project.Client != null && project.Client.Email == userEmailRestriction);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(project => project.Status == filter.Status.Value);
        }

        if (filter.ManagerId.HasValue)
        {
            query = query.Where(project => project.ManagerId == filter.ManagerId.Value);
        }

        if (filter.ClientId.HasValue)
        {
            query = query.Where(project => project.ClientId == filter.ClientId.Value);
        }

        if (filter.HouseType.HasValue)
        {
            query = query.Where(project => project.HouseType == filter.HouseType.Value);
        }

        if (filter.MinBudget.HasValue)
        {
            query = query.Where(project => project.EstimatedBudget >= filter.MinBudget.Value);
        }

        if (filter.MaxBudget.HasValue)
        {
            query = query.Where(project => project.EstimatedBudget <= filter.MaxBudget.Value);
        }

        if (filter.StartDateFrom.HasValue)
        {
            query = query.Where(project => project.StartDate >= filter.StartDateFrom.Value);
        }

        if (filter.StartDateTo.HasValue)
        {
            query = query.Where(project => project.StartDate <= filter.StartDateTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.Trim();
            query = query.Where(project =>
                EF.Functions.ILike(project.Title, $"%{search}%") ||
                EF.Functions.ILike(project.Location, $"%{search}%") ||
                (project.Description != null && EF.Functions.ILike(project.Description, $"%{search}%")) ||
                (project.Client != null && EF.Functions.ILike(project.Client.FullName, $"%{search}%")) ||
                (project.Manager != null && EF.Functions.ILike(project.Manager.FullName, $"%{search}%")));
        }

        query = pagination.SortBy?.Trim().ToLowerInvariant() switch
        {
            "title" => pagination.IsDescending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            "location" => pagination.IsDescending ? query.OrderByDescending(x => x.Location) : query.OrderBy(x => x.Location),
            "startdate" => pagination.IsDescending ? query.OrderByDescending(x => x.StartDate) : query.OrderBy(x => x.StartDate),
            "deadline" => pagination.IsDescending ? query.OrderByDescending(x => x.Deadline) : query.OrderBy(x => x.Deadline),
            "estimatedbudget" => pagination.IsDescending ? query.OrderByDescending(x => x.EstimatedBudget) : query.OrderBy(x => x.EstimatedBudget),
            "status" => pagination.IsDescending ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<HouseProject>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    public async Task<HouseProject?> GetDetailsByIdAsync(
        int id,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default)
    {
        IQueryable<HouseProject> query = BaseQuery()
            .Include(project => project.Houses.Where(house => !house.IsDeleted))
            .Include(project => project.ConstructionStages.Where(stage => !stage.IsDeleted))
            .Include(project => project.TaskItems.Where(task => !task.IsDeleted))
            .Include(project => project.Payments.Where(payment => !payment.IsDeleted))
            .Include(project => project.Documents.Where(document => !document.IsDeleted));

        if (managerRestriction.HasValue)
        {
            query = query.Where(project => project.ManagerId == managerRestriction.Value);
        }

        if (!string.IsNullOrWhiteSpace(userEmailRestriction))
        {
            query = query.Where(project => project.Client != null && project.Client.Email == userEmailRestriction);
        }

        return await query.FirstOrDefaultAsync(project => project.Id == id, cancellationToken);
    }

    public Task<bool> IsManagerAssignedAsync(int projectId, int managerId, CancellationToken cancellationToken = default)
    {
        return Context.Set<HouseProject>()
            .AnyAsync(
                project => project.Id == projectId &&
                           !project.IsDeleted &&
                           project.ManagerId == managerId,
                cancellationToken);
    }

    public async Task<List<HouseProject>> GetActiveProjectsAsync(CancellationToken cancellationToken = default)
    {
        return await BaseQuery()
            .Where(project =>
                project.Status != Domain.Enums.HouseProjectStatus.Completed &&
                project.Status != Domain.Enums.HouseProjectStatus.Cancelled)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<HouseProject> BaseQuery()
    {
        return Context.Set<HouseProject>()
            .Include(project => project.Client)
            .Include(project => project.Manager)
            .Where(project => !project.IsDeleted);
    }
}
