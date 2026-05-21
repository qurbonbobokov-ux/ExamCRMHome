namespace Application.Interfaces;

using Application.Models;
using Application.DTOs;
using Application.Responce;



public interface IClientService
{
    Task<ApiResponse<PagedResponse<ClientDto>>> GetPagedAsync(PaginationParams pagination, ClientFilter filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<ClientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<ClientDto>> CreateAsync(CreateClientDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ClientDto>> UpdateAsync(int id, UpdateClientDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IManagerService
{
    Task<ApiResponse<PagedResponse<ManagerDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<ApiResponse<ManagerDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<ManagerDto>> CreateAsync(CreateManagerDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ManagerDto>> UpdateAsync(int id, UpdateManagerDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IHouseProjectService
{
    Task<ApiResponse<PagedResponse<HouseProjectDto>>> GetPagedAsync(PaginationParams pagination, HouseProjectFilter filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseProjectDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseProjectDto>> CreateAsync(CreateHouseProjectDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseProjectDto>> UpdateAsync(int id, UpdateHouseProjectDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IHouseService
{
    Task<ApiResponse<PagedResponse<HouseDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseDto>> CreateAsync(CreateHouseDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<HouseDto>> UpdateAsync(int id, UpdateHouseDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IConstructionStageService
{
    Task<ApiResponse<PagedResponse<ConstructionStageDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<ApiResponse<ConstructionStageDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<ConstructionStageDto>> CreateAsync(CreateConstructionStageDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ConstructionStageDto>> UpdateAsync(int id, UpdateConstructionStageDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ITaskService
{
    Task<ApiResponse<PagedResponse<TaskItemDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<ApiResponse<TaskItemDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<TaskItemDto>> CreateAsync(CreateTaskItemDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<TaskItemDto>> UpdateAsync(int id, UpdateTaskItemDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IPaymentService
{
    Task<ApiResponse<PagedResponse<PaymentDto>>> GetPagedAsync(PaginationParams pagination, PaymentFilter filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PaymentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<PaymentDto>> CreateAsync(CreatePaymentDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PaymentDto>> UpdateAsync(int id, UpdatePaymentDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IDocumentService
{
    Task<ApiResponse<PagedResponse<DocumentDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<ApiResponse<DocumentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<DocumentDto>> CreateAsync(CreateDocumentDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<DocumentDto>> UpdateAsync(int id, UpdateDocumentDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<ApiResponse<DashboardStatsDto>> GetStatsAsync(CancellationToken cancellationToken = default);
    Task WarmUpAsync(CancellationToken cancellationToken = default);
}

