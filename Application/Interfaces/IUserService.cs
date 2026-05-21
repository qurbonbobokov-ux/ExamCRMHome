using Application.DTOs.Users;
using Application.Responce;

namespace Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<List<UserDto>>> GetAllAsync();
    Task<ApiResponse<UserDto>> GetByIdAsync(int id);
    Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);
}
