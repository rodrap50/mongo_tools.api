using MongoDB.Driver;

namespace MongoTools.Services;

public class MongoClientFactory: IMongoClientFactory
{
    public IMongoClient CreateClient(string connectionString) => new MongoClient(connectionString);
}