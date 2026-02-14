using SchoolManagementApi.DTOs.User;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly MongoDbContext _adminContext;
    private readonly TenantContext _tenantContext;

    public UserService(IUserRepository userRepo, MongoDbContext adminContext, TenantContext tenantContext)
    {
        _userRepo = userRepo;
        _adminContext = adminContext;
        _tenantContext = tenantContext;
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        var users = await _userRepo.GetAllAsync();
        return users.Select(MapToResponse).ToList();
    }

    public async Task<List<UserResponse>> GetByRoleAsync(UserRole role)
    {
        var users = await _userRepo.GetByRoleAsync(role);
        return users.Select(MapToResponse).ToList();
    }

    public async Task<UserResponse> GetByIdAsync(string id)
    {
        var user = await _userRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("User not found.");
        return MapToResponse(user);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        if (await _userRepo.ExistsByEmailAsync(request.Email))
            throw new ArgumentException("A user with this email already exists.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash(request.Password),
            Role = request.Role,
            Cpf = request.Cpf,
            Phone = request.Phone,
            DateOfBirth = request.DateOfBirth,
            RegistrationNumber = request.RegistrationNumber,
            ParentName = request.ParentName
        };

        await _userRepo.CreateAsync(user);

        // Create email → school mapping in admin DB
        if (!string.IsNullOrEmpty(_tenantContext.SchoolId))
        {
            await _adminContext.UserSchoolMappings.InsertOneAsync(new UserSchoolMapping
            {
                Email = request.Email,
                SchoolId = _tenantContext.SchoolId
            });
        }

        return MapToResponse(user);
    }

    public async Task<UserResponse> UpdateAsync(string id, UpdateUserRequest request)
    {
        var user = await _userRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        if (request.FullName != null) user.FullName = request.FullName;
        if (request.Phone != null) user.Phone = request.Phone;
        if (request.DateOfBirth.HasValue) user.DateOfBirth = request.DateOfBirth;
        if (request.ParentName != null) user.ParentName = request.ParentName;
        if (request.IsActive.HasValue) user.IsActive = request.IsActive.Value;

        await _userRepo.UpdateAsync(user);
        return MapToResponse(user);
    }

    public async Task ToggleActiveAsync(string id)
    {
        var user = await _userRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        user.IsActive = !user.IsActive;
        await _userRepo.UpdateAsync(user);
    }

    private static UserResponse MapToResponse(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToString(),
        Cpf = user.Cpf,
        Phone = user.Phone,
        DateOfBirth = user.DateOfBirth,
        RegistrationNumber = user.RegistrationNumber,
        ParentName = user.ParentName,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
