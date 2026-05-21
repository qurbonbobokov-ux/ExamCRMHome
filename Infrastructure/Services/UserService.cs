using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responce;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class UserService(UserManager<ApplicationUser> userManager) : IUserService
{
    public async Task<ApiResponse<List<UserDto>>> GetAllAsync()
    {
        var users = userManager.Users.ToList();
        var result = new List<UserDto>();

        foreach (var user in users)
        {
            result.Add(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                Roles = await userManager.GetRolesAsync(user)
            });
        }

        return ApiResponse<List<UserDto>>.Ok(result);
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return ApiResponse<UserDto>.Fail("User not found.", 404);
        }

        return ApiResponse<UserDto>.Ok(new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            UserName = user.UserName,
            Email = user.Email,
            Roles = await userManager.GetRolesAsync(user)
        });
    }

    public async Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return ApiResponse<UserDto>.Fail("User not found.", 404);
        }

        user.FullName = dto.FullName ?? user.FullName;
        user.UserName = dto.UserName ?? user.UserName;
        user.Email = dto.Email ?? user.Email;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return ApiResponse<UserDto>.Fail(
                "User update failed.",
                400,
                result.Errors.Select(static x => x.Description));
        }

        return await GetByIdAsync(id);
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return ApiResponse<string>.Fail("User not found.", 404);
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail(
                "User deletion failed.",
                400,
                result.Errors.Select(static x => x.Description));
        }

        return ApiResponse<string>.Ok("User deleted");
    }
}
