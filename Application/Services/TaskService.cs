namespace Application.Services;

using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;
using Application.Responce;


public class TaskService(
    IGenericRepository<TaskItem> taskRepository,
    IHouseProjectRepository houseProjectRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), ITaskService
{
    public async Task<ApiResponse<PagedResponse<TaskItemDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var tasks = await taskRepository.GetAllAsync(cancellationToken);
        var accessible = IsAdmin
            ? tasks
            : await FilterAccessibleAsync(tasks, x => x.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken);

        IEnumerable<TaskItem> query = accessible;
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            query = query.Where(x =>
                x.Title.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ||
                (x.Description?.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        query = pagination.SortBy?.ToLowerInvariant() switch
        {
            "duedate" => pagination.IsDescending ? query.OrderByDescending(x => x.DueDate) : query.OrderBy(x => x.DueDate),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };

        var paged = ToPaged(query.Select(x => x.ToDto()), pagination);
        return ApiResponse<PagedResponse<TaskItemDto>>.Ok(paged, "Tasks retrieved successfully.");
    }

    public async Task<ApiResponse<TaskItemDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await taskRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<TaskItemDto>.Fail("Task not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken))
        {
            return ApiResponse<TaskItemDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<TaskItemDto>.Ok(entity.ToDto(), "Task retrieved successfully.");
    }

    public async Task<ApiResponse<TaskItemDto>> CreateAsync(CreateTaskItemDto request, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(request.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<TaskItemDto>.Fail("Access denied.", 403);
        }

        var entity = new TaskItem
        {
            HouseProjectId = request.HouseProjectId,
            ManagerId = request.ManagerId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = request.Status,
            DueDate = request.DueDate
        };

        await taskRepository.AddAsync(entity, cancellationToken);
        await taskRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<TaskItemDto>.Ok(entity.ToDto(), "Task created successfully.", 201);
    }

    public async Task<ApiResponse<TaskItemDto>> UpdateAsync(int id, UpdateTaskItemDto request, CancellationToken cancellationToken = default)
    {
        var entity = await taskRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<TaskItemDto>.Fail("Task not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<TaskItemDto>.Fail("Access denied.", 403);
        }

        entity.HouseProjectId = request.HouseProjectId;
        entity.ManagerId = request.ManagerId;
        entity.Title = request.Title;
        entity.Description = request.Description;
        entity.Priority = request.Priority;
        entity.Status = request.Status;
        entity.DueDate = request.DueDate;

        taskRepository.Update(entity);
        await taskRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<TaskItemDto>.Ok(entity.ToDto(), "Task updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await taskRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Task not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        taskRepository.Delete(entity);
        await taskRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Task deleted successfully.");
    }
}
