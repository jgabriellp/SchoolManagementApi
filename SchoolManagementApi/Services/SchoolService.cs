using System.Text.RegularExpressions;
using SchoolManagementApi.DTOs.School;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class SchoolService : ISchoolService
{
    private readonly ISchoolRepository _schoolRepo;
    private readonly TenantMongoDbFactory _tenantFactory;
    private readonly MongoDbIndexManager _indexManager;
    private readonly MongoDbContext _adminContext;

    public SchoolService(
        ISchoolRepository schoolRepo,
        TenantMongoDbFactory tenantFactory,
        MongoDbIndexManager indexManager,
        MongoDbContext adminContext)
    {
        _schoolRepo = schoolRepo;
        _tenantFactory = tenantFactory;
        _indexManager = indexManager;
        _adminContext = adminContext;
    }

    public async Task<List<SchoolResponse>> GetAllAsync()
    {
        var schools = await _schoolRepo.GetAllAsync();
        return schools.Select(MapToResponse).ToList();
    }

    public async Task<SchoolResponse> GetByIdAsync(string id)
    {
        var school = await _schoolRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("School not found.");
        return MapToResponse(school);
    }

    public async Task<SchoolResponse> CreateAsync(CreateSchoolRequest request)
    {
        if (await _schoolRepo.ExistsByCnpjAsync(request.Cnpj))
            throw new ArgumentException("A school with this CNPJ already exists.");

        var slug = GenerateSlug(request.Name);
        var dbName = $"school_{slug}_{Guid.NewGuid().ToString()[..8]}";

        var school = new School
        {
            Name = request.Name,
            Slug = slug,
            Cnpj = request.Cnpj,
            Email = request.Email,
            Phone = request.Phone,
            City = request.City,
            State = request.State,
            DatabaseName = dbName
        };

        await _schoolRepo.CreateAsync(school);

        // Provision tenant database: create indexes and seed admin user
        var tenantDb = _tenantFactory.GetDatabase(school.DatabaseName);
        await _indexManager.CreateIndexesAsync(tenantDb);

        var adminUser = new User
        {
            FullName = request.AdminFullName,
            Email = request.AdminEmail,
            PasswordHash = PasswordHasher.Hash(request.AdminPassword),
            Role = UserRole.Admin
        };

        var usersCollection = tenantDb.GetCollection<User>("users");
        await usersCollection.InsertOneAsync(adminUser);

        // Create email → school mapping in admin DB
        await _adminContext.UserSchoolMappings.InsertOneAsync(new UserSchoolMapping
        {
            Email = request.AdminEmail,
            SchoolId = school.Id
        });

        return MapToResponse(school);
    }

    public async Task<SchoolResponse> UpdateAsync(string id, CreateSchoolRequest request)
    {
        var school = await _schoolRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("School not found.");

        school.Name = request.Name;
        school.Cnpj = request.Cnpj;
        school.Email = request.Email;
        school.Phone = request.Phone;
        school.City = request.City;
        school.State = request.State;

        await _schoolRepo.UpdateAsync(school);
        return MapToResponse(school);
    }

    public async Task ToggleActiveAsync(string id)
    {
        var school = await _schoolRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("School not found.");

        school.IsActive = !school.IsActive;
        await _schoolRepo.UpdateAsync(school);
    }

    private static string GenerateSlug(string name)
    {
        var slug = name.ToLower().Trim();
        slug = Regex.Replace(slug, @"[áàãâä]", "a");
        slug = Regex.Replace(slug, @"[éèêë]", "e");
        slug = Regex.Replace(slug, @"[íìîï]", "i");
        slug = Regex.Replace(slug, @"[óòõôö]", "o");
        slug = Regex.Replace(slug, @"[úùûü]", "u");
        slug = Regex.Replace(slug, @"[ç]", "c");
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-");
        return slug.Trim('-');
    }

    private static SchoolResponse MapToResponse(School school) => new()
    {
        Id = school.Id,
        Name = school.Name,
        Slug = school.Slug,
        Cnpj = school.Cnpj,
        Email = school.Email,
        Phone = school.Phone,
        City = school.City,
        State = school.State,
        IsActive = school.IsActive,
        Plan = school.Plan,
        CreatedAt = school.CreatedAt
    };
}
