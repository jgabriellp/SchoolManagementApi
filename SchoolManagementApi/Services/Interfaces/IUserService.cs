using SchoolManagementApi.DTOs.User;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Services.Interfaces;

public interface IUserService
{
    Task<List<UserResponse>> GetAllAsync();
    Task<List<UserResponse>> GetByRoleAsync(UserRole role);
    Task<UserResponse> GetByIdAsync(string id);
    Task<UserResponse> CreateAsync(CreateUserRequest request);
    Task<UserResponse> UpdateAsync(string id, UpdateUserRequest request);
    Task ToggleActiveAsync(string id);
}
