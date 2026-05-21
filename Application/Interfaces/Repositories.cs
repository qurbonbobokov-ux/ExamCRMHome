namespace Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Common;
using Domain.Entities;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IClientRepository : IGenericRepository<Client>
{
    Task<PagedResponse<Client>> GetPagedAsync(
        PaginationParams pagination,
        ClientFilter filter,
        string? emailRestriction,
        CancellationToken cancellationToken = default);
}

public interface IManagerRepository : IGenericRepository<Manager>
{
    Task<PagedResponse<Manager>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<Manager?> GetByApplicationUserIdAsync(int applicationUserId, CancellationToken cancellationToken = default);
    Task<Manager?> GetByIdWithUserAsync(int id, CancellationToken cancellationToken = default);
}

public interface IHouseProjectRepository : IGenericRepository<HouseProject>
{
    Task<PagedResponse<HouseProject>> GetPagedAsync(
        PaginationParams pagination,
        HouseProjectFilter filter,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default);

    Task<HouseProject?> GetDetailsByIdAsync(
        int id,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default);

    Task<bool> IsManagerAssignedAsync(int projectId, int managerId, CancellationToken cancellationToken = default);
    Task<List<HouseProject>> GetActiveProjectsAsync(CancellationToken cancellationToken = default);
}

public interface IPaymentRepository : IGenericRepository<Payment>
{
    Task<PagedResponse<Payment>> GetPagedAsync(
        PaginationParams pagination,
        PaymentFilter filter,
        int? managerRestriction,
        string? userEmailRestriction,
        CancellationToken cancellationToken = default);
}

public interface IDashboardRepository
{
    Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default);
}

