using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;

namespace SchoolManagementApi.Repositories.Tenant;

public abstract class TenantRepositoryBase<T>
{
    private readonly TenantMongoDbFactory _factory;
    private readonly string _collectionName;
    private IMongoCollection<T>? _collection;

    protected IMongoCollection<T> Collection
        => _collection ??= _factory.GetDatabase().GetCollection<T>(_collectionName);

    protected TenantRepositoryBase(TenantMongoDbFactory factory, string collectionName)
    {
        _factory = factory;
        _collectionName = collectionName;
    }
}
