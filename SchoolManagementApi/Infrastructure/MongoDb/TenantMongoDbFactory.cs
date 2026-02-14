using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.Infrastructure.Auth;

namespace SchoolManagementApi.Infrastructure.MongoDb;

public class TenantMongoDbFactory
{
    private readonly MongoClient _client;
    private readonly TenantContext _tenantContext;

    public TenantMongoDbFactory(IOptions<MongoDbSettings> settings, TenantContext tenantContext)
    {
        _client = new MongoClient(settings.Value.ConnectionString);
        _tenantContext = tenantContext;
    }

    public IMongoDatabase GetDatabase()
    {
        if (string.IsNullOrEmpty(_tenantContext.DatabaseName))
            throw new InvalidOperationException("Tenant not resolved. DatabaseName is not set.");

        return _client.GetDatabase(_tenantContext.DatabaseName);
    }

    public IMongoDatabase GetDatabase(string databaseName)
    {
        return _client.GetDatabase(databaseName);
    }
}
