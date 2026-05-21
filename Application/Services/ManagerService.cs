using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Constants;
using Domain.Entities;
using Application.Responce;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class ManagerService(
    IManagerRepository managerRepository,
    UserManager<ApplicationUser> userManager,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IManagerService
{
    public async Task<ApiResponse<PagedResponse<ManagerDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        if (!IsAdmin)
        {
            return ApiResponse<PagedResponse<ManagerDto>>.Fail("Access denied.", 403);
        }

        var result = await managerRepository.GetPagedAsync(pagination, cancellationToken);
        return ApiResponse<PagedResponse<ManagerDto>>.Ok(ToPaged(result, x => x.ToDto()), "Managers retrieved successfully.");
    }

    public async Task<ApiResponse<ManagerDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var manager = await managerRepository.GetByIdWithUserAsync(id, cancellationToken);
        if (manager is null)
        {
            return ApiResponse<ManagerDto>.Fail("Manager not found.", 404);
        }

        if (!IsAdmin)
        {
            var currentManagerId = await GetCurrentManagerIdAsync(managerRepository, cancellationToken);
            if (currentManagerId != id)
            {
                return ApiResponse<ManagerDto>.Fail("Access denied.", 403);
            }
        }

        return ApiResponse<ManagerDto>.Ok(manager.ToDto(), "Manager retrieved successfully.");
    }

    public async Task<ApiResponse<ManagerDto>> CreateAsync(CreateManagerDto request, CancellationToken cancellationToken = default)
    {
        if (!IsAdmin)
        {
            return ApiResponse<ManagerDto>.Fail("Access denied.", 403);
        }

        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return ApiResponse<ManagerDto>.Fail("A user with this email already exists.", 400);
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email,
            PhoneNumber = request.Phone,
            Role = RoleConstants.Manager
        };

        var createUserResult = await userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            return ApiResponse<ManagerDto>.Fail("Unable to create manager user.", 400, createUserResult.Errors.Select(x => x.Description));
        }

        await userManager.AddToRoleAsync(user, RoleConstants.Manager);

        var manager = new Manager
        {
            ApplicationUserId = user.Id,
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Position = request.Position,
            IsActive = request.IsActive
        };

        await managerRepository.AddAsync(manager, cancellationToken);
        await managerRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<ManagerDto>.Ok(manager.ToDto(), "Manager created successfully.", 201);
    }

    public async Task<ApiResponse<ManagerDto>> UpdateAsync(int id, UpdateManagerDto request, CancellationToken cancellationToken = default)
    {
        if (!IsAdmin)
        {
            return ApiResponse<ManagerDto>.Fail("Access denied.", 403);
        }

        var manager = await managerRepository.GetByIdWithUserAsync(id, cancellationToken);
        if (manager is null || manager.ApplicationUser is null)
        {
            return ApiResponse<ManagerDto>.Fail("Manager not found.", 404);
        }

        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null && existingUser.Id != manager.ApplicationUserId)
        {
            return ApiResponse<ManagerDto>.Fail("A user with this email already exists.", 400);
        }

        manager.FullName = request.FullName;
        manager.Phone = request.Phone;
        manager.Email = request.Email;
        manager.Position = request.Position;
        manager.IsActive = request.IsActive;

        manager.ApplicationUser.FullName = request.FullName;
        manager.ApplicationUser.Email = request.Email;
        manager.ApplicationUser.UserName = request.Email;
        manager.ApplicationUser.PhoneNumber = request.Phone;
        manager.ApplicationUser.Role = RoleConstants.Manager;

        managerRepository.Update(manager);
        await managerRepository.SaveChangesAsync(cancellationToken);

        var updateResult = await userManager.UpdateAsync(manager.ApplicationUser);
        if (!updateResult.Succeeded)
        {
            return ApiResponse<ManagerDto>.Fail("Unable to update manager user.", 400, updateResult.Errors.Select(x => x.Description));
        }

        await InvalidateProjectRelatedCachesAsync();
        return ApiResponse<ManagerDto>.Ok(manager.ToDto(), "Manager updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!IsAdmin)
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        var manager = await managerRepository.GetByIdWithUserAsync(id, cancellationToken);
        if (manager is null)
        {
            return ApiResponse<bool>.Fail("Manager not found.", 404);
        }

        managerRepository.Delete(manager);

        if (manager.ApplicationUser is not null)
        {
            manager.ApplicationUser.IsDeleted = true;
            await userManager.UpdateAsync(manager.ApplicationUser);
        }

        await managerRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Manager deleted successfully.");
    }
}
