using MongoDB.Driver;

namespace MongoTools.Services;

public interface IMongoClientFactory
{
    IMongoClient CreateClient(string connectionString);
}
