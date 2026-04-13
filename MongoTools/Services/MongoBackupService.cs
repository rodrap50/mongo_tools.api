namespace MongoTools.Services;
using Models;
using MongoDB.Bson;
using MongoDB.Driver;

public class MongoBackupService (IMongoClientFactory clientFactory, IFileService fileService, ITaskStore taskStore): IMongoBackupService
{
    public async Task BackupAsync(string taskId, string connectionString, string? specificDatabase, string outputPath)
    {
        try
        {
            taskStore.UpdateTask(taskId, t => t.Status = MongoTaskStatus.Running);

            var client = clientFactory.CreateClient(connectionString);
            var databases = await GetDatabasesToBackupAsync(client, specificDatabase);

            fileService.EnsureDirectoryExists(outputPath);

            foreach (var dbName in databases)
            {
                await BackupDatabaseAsync(client, dbName, outputPath);
            }

            taskStore.UpdateTask(taskId, t => 
            {
                t.Status = MongoTaskStatus.Completed;
                t.FinishedAt = DateTime.UtcNow;
                t.ResultPath = outputPath;
            });
        }
        catch (Exception ex)
        {
            taskStore.UpdateTask(taskId, t => 
            {
                t.Status = MongoTaskStatus.Failed;
                t.Error = ex.Message;
                t.FinishedAt = DateTime.UtcNow;
            });
        }
    }

    public async Task RestoreAsync(string taskId, string connectionString, string? specificDatabase, string inputPath)
    {
        try
        {
            taskStore.UpdateTask(taskId, t => t.Status = MongoTaskStatus.Running);

            var client = clientFactory.CreateClient(connectionString);
            var files = fileService.GetBackupFiles(inputPath, specificDatabase);

            foreach (var file in files)
            {
                await RestoreDatabaseAsync(client, file);
            }

            taskStore.UpdateTask(taskId, t => 
            {
                t.Status = MongoTaskStatus.Completed;
                t.FinishedAt = DateTime.UtcNow;
            });
        }
        catch (Exception ex)
        {
            taskStore.UpdateTask(taskId, t => 
            {
                t.Status = MongoTaskStatus.Failed;
                t.Error = ex.Message;
                t.FinishedAt = DateTime.UtcNow;
            });
        }
    }
    
    private async Task<List<string>> GetDatabasesToBackupAsync(IMongoClient client, string? specificDatabase)
    {
        if (!string.IsNullOrEmpty(specificDatabase))
            return new List<string> { specificDatabase };

        var cursor = await client.ListDatabaseNamesAsync();
        var databases = await cursor.ToListAsync();
        return databases.Where(db => db != "admin" && db != "local" && db != "config").ToList();
    }

    private async Task BackupDatabaseAsync(IMongoClient client, string databaseName, string outputPath)
    {
        var database = client.GetDatabase(databaseName);
        var collections = await GetCollectionNamesAsync(database);
        var backupData = new DatabaseBackup { DatabaseName = databaseName, Collections = new List<CollectionBackup>() };

        foreach (var collectionName in collections)
        {
            var collectionBackup = await BackupCollectionAsync(database, collectionName);
            backupData.Collections.Add(collectionBackup);
        }

        var fileName = fileService.GenerateBackupFileName(outputPath, databaseName);
        await fileService.WriteBackupAsync(fileName, backupData);
    }

    private async Task<CollectionBackup> BackupCollectionAsync(IMongoDatabase database, string collectionName)
    {
        var collection = database.GetCollection<BsonDocument>(collectionName);
        var documents = await collection.Find(new BsonDocument()).ToListAsync();
        
        return new CollectionBackup
        {
            CollectionName = collectionName,
            Documents = documents.Select(doc => doc.ToJson()).ToList()
        };
    }

    private async Task<List<string>> GetCollectionNamesAsync(IMongoDatabase database)
    {
        var cursor = await database.ListCollectionNamesAsync();
        return await cursor.ToListAsync();
    }

    private async Task RestoreDatabaseAsync(IMongoClient client, string backupFilePath)
    {
        var backupData = await fileService.ReadBackupAsync(backupFilePath);
        var database = client.GetDatabase(backupData.DatabaseName);

        foreach (var collectionBackup in backupData.Collections)
        {
            await RestoreCollectionAsync(database, collectionBackup);
        }
    }

    private async Task RestoreCollectionAsync(IMongoDatabase database, CollectionBackup collectionBackup)
    {
        var collection = database.GetCollection<BsonDocument>(collectionBackup.CollectionName);
        
        if (collectionBackup.Documents.Count == 0)
            return;

        var documents = collectionBackup.Documents.Select(BsonDocument.Parse).ToList();
        await collection.InsertManyAsync(documents);
    }
}