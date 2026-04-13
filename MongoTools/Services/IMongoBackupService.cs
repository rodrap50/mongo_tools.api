namespace MongoTools.Services;

public interface IMongoBackupService
{
    Task BackupAsync(string taskId, string connectionString, string? specificDatabase, string outputPath);
    Task RestoreAsync(string taskId, string connectionString, string? specificDatabase, string inputPath);
}