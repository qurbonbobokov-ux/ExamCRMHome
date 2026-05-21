using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Responce;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IClientRepository clientRepository,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || user.IsDeleted)
        {
            return ApiResponse<AuthResponseDto>.Fail("Invalid credentials.", 401);
        }

        var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            return ApiResponse<AuthResponseDto>.Fail("Invalid credentials.", 401);
        }

        var roles = await userManager.GetRolesAsync(user);
        var token = await jwtTokenService.GenerateTokenAsync(user, roles);

        return ApiResponse<AuthResponseDto>.Ok(
            new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? user.Role
            },
            "Login successful.");
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return ApiResponse<AuthResponseDto>.Fail("A user with this email already exists.", 400);
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = string.IsNullOrWhiteSpace(request.UserName)
                ? request.Email
                : request.UserName,
            PhoneNumber = string.Empty,
            Role = RoleConstants.User
        };

        var createUserResult = await userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            return ApiResponse<AuthResponseDto>.Fail(
                "Registration failed.",
                400,
                createUserResult.Errors.Select(static x => x.Description));
        }

        await userManager.AddToRoleAsync(user, RoleConstants.User);

        var client = new Client
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = string.Empty,
            Status = ClientStatus.New
        };

        await clientRepository.AddAsync(client, cancellationToken);
        await clientRepository.SaveChangesAsync(cancellationToken);

        var roles = await userManager.GetRolesAsync(user);
        var token = await jwtTokenService.GenerateTokenAsync(user, roles);

        return ApiResponse<AuthResponseDto>.Ok(
            new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? user.Role
            },
            "Registration successful.",
            201);
    }

    public async Task<ApiResponse<string>> ChangePasswordAsync(
        int userId,
        ChangePasswordDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || user.IsDeleted)
        {
            return ApiResponse<string>.Fail("User not found.", 404);
        }

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail(
                "Password change failed.",
                400,
                result.Errors.Select(static x => x.Description));
        }

        return ApiResponse<string>.Ok("Password changed successfully.");
    }
}
