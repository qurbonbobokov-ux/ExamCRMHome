namespace Application.Services;
using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;
using Application.Responce;


public class ConstructionStageService(
    IGenericRepository<ConstructionStage> stageRepository,
    IHouseProjectRepository houseProjectRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IConstructionStageService
{
    public async Task<ApiResponse<PagedResponse<ConstructionStageDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var stages = await stageRepository.GetAllAsync(cancellationToken);
        var accessible = IsAdmin
            ? stages
            : await FilterAccessibleAsync(stages, x => x.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken);

        IEnumerable<ConstructionStage> query = accessible;
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            query = query.Where(x =>
                x.Name.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ||
                (x.Description?.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        query = pagination.SortBy?.ToLowerInvariant() switch
        {
            "order" => pagination.IsDescending ? query.OrderByDescending(x => x.Order) : query.OrderBy(x => x.Order),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };

        var paged = ToPaged(query.Select(x => x.ToDto()), pagination);
        return ApiResponse<PagedResponse<ConstructionStageDto>>.Ok(paged, "Construction stages retrieved successfully.");
    }

    public async Task<ApiResponse<ConstructionStageDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await stageRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<ConstructionStageDto>.Fail("Construction stage not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken))
        {
            return ApiResponse<ConstructionStageDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<ConstructionStageDto>.Ok(entity.ToDto(), "Construction stage retrieved successfully.");
    }

    public async Task<ApiResponse<ConstructionStageDto>> CreateAsync(CreateConstructionStageDto request, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(request.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<ConstructionStageDto>.Fail("Access denied.", 403);
        }

        if (await houseProjectRepository.GetByIdAsync(request.HouseProjectId, cancellationToken) is null)
        {
            return ApiResponse<ConstructionStageDto>.Fail("Project not found.", 404);
        }

        var entity = new ConstructionStage
        {
            HouseProjectId = request.HouseProjectId,
            Name = request.Name,
            Description = request.Description,
            Order = request.Order,
            Status = request.Status,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ProgressPercent = request.ProgressPercent
        };

        await stageRepository.AddAsync(entity, cancellationToken);
        await stageRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<ConstructionStageDto>.Ok(entity.ToDto(), "Construction stage created successfully.", 201);
    }

    public async Task<ApiResponse<ConstructionStageDto>> UpdateAsync(int id, UpdateConstructionStageDto request, CancellationToken cancellationToken = default)
    {
        var entity = await stageRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<ConstructionStageDto>.Fail("Construction stage not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<ConstructionStageDto>.Fail("Access denied.", 403);
        }

        entity.HouseProjectId = request.HouseProjectId;
        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.Order = request.Order;
        entity.Status = request.Status;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.ProgressPercent = request.ProgressPercent;

        stageRepository.Update(entity);
        await stageRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<ConstructionStageDto>.Ok(entity.ToDto(), "Construction stage updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await stageRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Construction stage not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        stageRepository.Delete(entity);
        await stageRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Construction stage deleted successfully.");
    }
}
