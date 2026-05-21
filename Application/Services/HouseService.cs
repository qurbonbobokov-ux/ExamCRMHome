namespace Application.Services;

using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;

using Application.Responce;

public class HouseService(
    IGenericRepository<House> houseRepository,
    IHouseProjectRepository houseProjectRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IHouseService
{
    public async Task<ApiResponse<PagedResponse<HouseDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var houses = await houseRepository.GetAllAsync(cancellationToken);
        var accessible = IsAdmin
            ? houses
            : await FilterAccessibleAsync(houses, x => x.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken);

        IEnumerable<House> query = accessible;
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            query = query.Where(x =>
                x.RoofType.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ||
                x.FoundationType.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase));
        }

        query = pagination.SortBy?.ToLowerInvariant() switch
        {
            "totalarea" => pagination.IsDescending ? query.OrderByDescending(x => x.TotalArea) : query.OrderBy(x => x.TotalArea),
            "floorcount" => pagination.IsDescending ? query.OrderByDescending(x => x.FloorCount) : query.OrderBy(x => x.FloorCount),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };

        var paged = ToPaged(query.Select(x => x.ToDto()), pagination);
        return ApiResponse<PagedResponse<HouseDto>>.Ok(paged, "Houses retrieved successfully.");
    }

    public async Task<ApiResponse<HouseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var house = await houseRepository.GetByIdAsync(id, cancellationToken);
        if (house is null)
        {
            return ApiResponse<HouseDto>.Fail("House not found.", 404);
        }

        if (!await CanAccessProjectAsync(house.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken))
        {
            return ApiResponse<HouseDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<HouseDto>.Ok(house.ToDto(), "House retrieved successfully.");
    }

    public async Task<ApiResponse<HouseDto>> CreateAsync(CreateHouseDto request, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(request.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<HouseDto>.Fail("Access denied.", 403);
        }

        var project = await houseProjectRepository.GetByIdAsync(request.HouseProjectId, cancellationToken);
        if (project is null)
        {
            return ApiResponse<HouseDto>.Fail("Project not found.", 404);
        }

        var entity = new House
        {
            HouseProjectId = request.HouseProjectId,
            TotalArea = request.TotalArea,
            FloorCount = request.FloorCount,
            RoomCount = request.RoomCount,
            BathroomCount = request.BathroomCount,
            Garage = request.Garage,
            Basement = request.Basement,
            MaterialType = request.MaterialType,
            RoofType = request.RoofType,
            FoundationType = request.FoundationType
        };

        await houseRepository.AddAsync(entity, cancellationToken);
        await houseRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<HouseDto>.Ok(entity.ToDto(), "House created successfully.", 201);
    }

    public async Task<ApiResponse<HouseDto>> UpdateAsync(int id, UpdateHouseDto request, CancellationToken cancellationToken = default)
    {
        var entity = await houseRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<HouseDto>.Fail("House not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<HouseDto>.Fail("Access denied.", 403);
        }

        entity.HouseProjectId = request.HouseProjectId;
        entity.TotalArea = request.TotalArea;
        entity.FloorCount = request.FloorCount;
        entity.RoomCount = request.RoomCount;
        entity.BathroomCount = request.BathroomCount;
        entity.Garage = request.Garage;
        entity.Basement = request.Basement;
        entity.MaterialType = request.MaterialType;
        entity.RoofType = request.RoofType;
        entity.FoundationType = request.FoundationType;

        houseRepository.Update(entity);
        await houseRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<HouseDto>.Ok(entity.ToDto(), "House updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await houseRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("House not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        houseRepository.Delete(entity);
        await houseRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "House deleted successfully.");
    }
}
