using Application.Interfaces;
using Application.Models;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PaymentRepository(ApplicationDbContext context)
    : GenericRepository<Payment>(context), IPaymentRepository
{
    public override async Task<Payment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Payment>()
            .Include(payment => payment.HouseProject)
            .FirstOrDefaultAsync(payment => payment.Id == id && !payment.IsDeleted, cancellationToken);
    }

    public async Task<PagedResponse<Payment>> GetPagedAsync(
        PaginationParams pagination,
        PaymentFilter filter,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Payment>()
            .Include(payment => payment.HouseProject)
                .ThenInclude(project => project!.Client)
            .Where(payment => !payment.IsDeleted);

        if (managerRestriction.HasValue)
        {
            query = query.Where(payment =>
                payment.HouseProject != null &&
                payment.HouseProject.ManagerId == managerRestriction.Value);
        }

        if (!string.IsNullOrWhiteSpace(userEmailRestriction))
        {
            query = query.Where(payment =>
                payment.HouseProject != null &&
                payment.HouseProject.Client != null &&
                payment.HouseProject.Client.Email == userEmailRestriction);
        }

        if (filter.ProjectId.HasValue)
        {
            query = query.Where(payment => payment.HouseProjectId == filter.ProjectId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(payment => payment.Status == filter.Status.Value);
        }

        if (filter.PaymentMethod.HasValue)
        {
            query = query.Where(payment => payment.PaymentMethod == filter.PaymentMethod.Value);
        }

        if (filter.DateFrom.HasValue)
        {
            query = query.Where(payment => payment.PaymentDate >= filter.DateFrom.Value);
        }

        if (filter.DateTo.HasValue)
        {
            query = query.Where(payment => payment.PaymentDate <= filter.DateTo.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            query = query.Where(payment => payment.Amount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            query = query.Where(payment => payment.Amount <= filter.MaxAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.Trim();
            query = query.Where(payment =>
                payment.Comment != null &&
                EF.Functions.ILike(payment.Comment, $"%{search}%"));
        }

        query = pagination.SortBy?.Trim().ToLowerInvariant() switch
        {
            "amount" => pagination.IsDescending ? query.OrderByDescending(x => x.Amount) : query.OrderBy(x => x.Amount),
            "paymentdate" => pagination.IsDescending ? query.OrderByDescending(x => x.PaymentDate) : query.OrderBy(x => x.PaymentDate),
            "status" => pagination.IsDescending ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Payment>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }
}
