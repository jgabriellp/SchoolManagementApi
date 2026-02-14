using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.Models.Admin;

namespace SchoolManagementApi.Infrastructure.MongoDb;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.AdminDatabaseName);
    }

    public IMongoDatabase Database => _database;

    public IMongoCollection<School> Schools => _database.GetCollection<School>("schools");
    public IMongoCollection<SuperAdminUser> SuperAdmins => _database.GetCollection<SuperAdminUser>("super_admins");
    public IMongoCollection<UserSchoolMapping> UserSchoolMappings => _database.GetCollection<UserSchoolMapping>("user_school_mappings");
}
