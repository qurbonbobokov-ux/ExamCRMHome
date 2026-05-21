namespace Application.Services;

using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;
using Application.Responce;


public class HouseProjectService(
    IHouseProjectRepository houseProjectRepository,
    IClientRepository clientRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IHouseProjectService
{
    public async Task<ApiResponse<PagedResponse<HouseProjectDto>>> GetPagedAsync(
        PaginationParams pagination,
        HouseProjectFilter filter,
        CancellationToken cancellationToken = default)
    {
        var managerRestriction = IsManager ? await GetCurrentManagerIdAsync(managerRepository, cancellationToken) : null;
        var userRestriction = IsUser ? UserContext.Email : null;
        var version = await GetVersionAsync(CacheKeys.ProjectsVersionKey);
        var cacheKey = CacheKeys.ProjectsList(
            version,
            $"{pagination.PageNumber}:{pagination.PageSize}:{pagination.Search}:{pagination.SortBy}:{pagination.IsDescending}:{filter.Status}:{filter.ManagerId}:{filter.ClientId}:{filter.HouseType}:{filter.MinBudget}:{filter.MaxBudget}:{filter.StartDateFrom:O}:{filter.StartDateTo:O}:{managerRestriction}:{userRestriction}");

        var cached = await CacheService.GetAsync<PagedResponse<HouseProjectDto>>(cacheKey);
        if (cached is not null)
        {
            return ApiResponse<PagedResponse<HouseProjectDto>>.Ok(cached, "Projects retrieved from cache.");
        }

        var projects = await houseProjectRepository.GetPagedAsync(
            pagination,
            filter,
            managerRestriction,
            userRestriction,
            cancellationToken);

        var response = ToPaged(projects, x => x.ToDto());
        await CacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5));

        return ApiResponse<PagedResponse<HouseProjectDto>>.Ok(response, "Projects retrieved successfully.");
    }

    public async Task<ApiResponse<HouseProjectDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var managerRestriction = IsManager ? await GetCurrentManagerIdAsync(managerRepository, cancellationToken) : null;
        var userRestriction = IsUser ? UserContext.Email : null;
        var version = await GetVersionAsync(CacheKeys.ProjectDetailsVersionKey);
        var cacheKey = CacheKeys.ProjectDetails(version, id);

        if (!IsUser && !IsManager)
        {
            var cached = await CacheService.GetAsync<HouseProjectDetailsDto>(cacheKey);
            if (cached is not null)
            {
                return ApiResponse<HouseProjectDetailsDto>.Ok(cached, "Project details retrieved from cache.");
            }
        }

        var project = await houseProjectRepository.GetDetailsByIdAsync(id, managerRestriction, userRestriction, cancellationToken);
        if (project is null)
        {
            return ApiResponse<HouseProjectDetailsDto>.Fail("Project not found or access denied.", 404);
        }

        var dto = project.ToDetailsDto();

        if (!IsUser && !IsManager)
        {
            await CacheService.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(10));
        }

        return ApiResponse<HouseProjectDetailsDto>.Ok(dto, "Project details retrieved successfully.");
    }

    public async Task<ApiResponse<HouseProjectDto>> CreateAsync(CreateHouseProjectDto request, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<HouseProjectDto>.Fail("Access denied.", 403);
        }

        var client = await clientRepository.GetByIdAsync(request.ClientId, cancellationToken);
        if (client is null)
        {
            return ApiResponse<HouseProjectDto>.Fail("Client not found.", 404);
        }

        int? managerId = request.ManagerId;
        if (IsManager)
        {
            managerId = await GetCurrentManagerIdAsync(managerRepository, cancellationToken);
            if (!managerId.HasValue)
            {
                return ApiResponse<HouseProjectDto>.Fail("Manager profile not found.", 403);
            }
        }
        else if (managerId.HasValue)
        {
            var manager = await managerRepository.GetByIdAsync(managerId.Value, cancellationToken);
            if (manager is null)
            {
                return ApiResponse<HouseProjectDto>.Fail("Manager not found.", 404);
            }
        }

        var entity = new HouseProject
        {
            ClientId = request.ClientId,
            ManagerId = managerId,
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            HouseType = request.HouseType,
            Status = request.Status,
            StartDate = request.StartDate,
            Deadline = request.Deadline,
            CompletedDate = request.CompletedDate,
            EstimatedBudget = request.EstimatedBudget,
            ActualCost = request.ActualCost,
            Client = client
        };

        if (managerId.HasValue)
        {
            entity.Manager = await managerRepository.GetByIdAsync(managerId.Value, cancellationToken);
        }

        await houseProjectRepository.AddAsync(entity, cancellationToken);
        await houseProjectRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<HouseProjectDto>.Ok(entity.ToDto(), "Project created successfully.", 201);
    }

    public async Task<ApiResponse<HouseProjectDto>> UpdateAsync(int id, UpdateHouseProjectDto request, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<HouseProjectDto>.Fail("Access denied.", 403);
        }

        var project = await houseProjectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return ApiResponse<HouseProjectDto>.Fail("Project not found.", 404);
        }

        if (!await CanAccessProjectAsync(project.Id, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<HouseProjectDto>.Fail("Access denied.", 403);
        }

        var client = await clientRepository.GetByIdAsync(request.ClientId, cancellationToken);
        if (client is null)
        {
            return ApiResponse<HouseProjectDto>.Fail("Client not found.", 404);
        }

        int? managerId = request.ManagerId;
        if (IsManager)
        {
            managerId = await GetCurrentManagerIdAsync(managerRepository, cancellationToken);
        }
        else if (managerId.HasValue && await managerRepository.GetByIdAsync(managerId.Value, cancellationToken) is null)
        {
            return ApiResponse<HouseProjectDto>.Fail("Manager not found.", 404);
        }

        project.ClientId = request.ClientId;
        project.ManagerId = managerId;
        project.Title = request.Title;
        project.Description = request.Description;
        project.Location = request.Location;
        project.HouseType = request.HouseType;
        project.Status = request.Status;
        project.StartDate = request.StartDate;
        project.Deadline = request.Deadline;
        project.CompletedDate = request.CompletedDate;
        project.EstimatedBudget = request.EstimatedBudget;
        project.ActualCost = request.ActualCost;
        project.Client = client;
        project.Manager = managerId.HasValue ? await managerRepository.GetByIdAsync(managerId.Value, cancellationToken) : null;

        houseProjectRepository.Update(project);
        await houseProjectRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<HouseProjectDto>.Ok(project.ToDto(), "Project updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (IsUser)
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        var project = await houseProjectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return ApiResponse<bool>.Fail("Project not found.", 404);
        }

        if (!await CanAccessProjectAsync(project.Id, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        houseProjectRepository.Delete(project);
        await houseProjectRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Project deleted successfully.");
    }
}

