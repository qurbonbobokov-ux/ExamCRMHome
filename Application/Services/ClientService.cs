namespace Application.Services;

using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;
using Application.Responce;
using Application.Kew;



public class ClientService(
    IClientRepository clientRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IClientService
{
    public async Task<ApiResponse<PagedResponse<ClientDto>>> GetPagedAsync(
        PaginationParams pagination,
        ClientFilter filter,
        CancellationToken cancellationToken = default)
    {
        var version = await GetVersionAsync(CacheKeys.ClientsVersionKey);
        var restriction = IsUser ? UserContext.Email : null;
        var cacheKey = CacheKeys.ClientsList(
            version,
            $"{pagination.PageNumber}:{pagination.PageSize}:{pagination.Search}:{pagination.SortBy}:{pagination.IsDescending}:{filter.Status}:{filter.CreatedDateFrom:O}:{filter.CreatedDateTo:O}:{restriction}");

        var cached = await CacheService.GetAsync<PagedResponse<ClientDto>>(cacheKey);
        if (cached is not null)
        {
            return ApiResponse<PagedResponse<ClientDto>>.Ok(cached, "Clients retrieved from cache.");
        }

        var result = await clientRepository.GetPagedAsync(pagination, filter, restriction, cancellationToken);
        var response = ToPaged(result, x => x.ToDto());
        await CacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5));

        return ApiResponse<PagedResponse<ClientDto>>.Ok(response, "Clients retrieved successfully.");
    }

    public async Task<ApiResponse<ClientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await clientRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<ClientDto>.Fail("Client not found.", 404);
        }

        if (IsUser && !string.Equals(entity.Email, UserContext.Email, StringComparison.OrdinalIgnoreCase))
        {
            return ApiResponse<ClientDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<ClientDto>.Ok(entity.ToDto(), "Client retrieved successfully.");
    }

    public async Task<ApiResponse<ClientDto>> CreateAsync(CreateClientDto request, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<ClientDto>.Fail("Access denied.", 403);
        }

        var entity = new Client
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address,
            Notes = request.Notes,
            Status = request.Status
        };

        await clientRepository.AddAsync(entity, cancellationToken);
        await clientRepository.SaveChangesAsync(cancellationToken);
        await InvalidateClientRelatedCachesAsync();

        return ApiResponse<ClientDto>.Ok(entity.ToDto(), "Client created successfully.", 201);
    }

    public async Task<ApiResponse<ClientDto>> UpdateAsync(int id, UpdateClientDto request, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<ClientDto>.Fail("Access denied.", 403);
        }

        var entity = await clientRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<ClientDto>.Fail("Client not found.", 404);
        }

        entity.FullName = request.FullName;
        entity.Phone = request.Phone;
        entity.Email = request.Email;
        entity.Address = request.Address;
        entity.Notes = request.Notes;
        entity.Status = request.Status;

        clientRepository.Update(entity);
        await clientRepository.SaveChangesAsync(cancellationToken);
        await InvalidateClientRelatedCachesAsync();

        return ApiResponse<ClientDto>.Ok(entity.ToDto(), "Client updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        var entity = await clientRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Client not found.", 404);
        }

        clientRepository.Delete(entity);
        await clientRepository.SaveChangesAsync(cancellationToken);
        await InvalidateClientRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Client deleted successfully.");
    }
}
