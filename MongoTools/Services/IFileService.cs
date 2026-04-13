namespace MongoTools.Services;
using Models;

public interface IFileService
{
    void EnsureDirectoryExists(string path);
    string GenerateBackupFileName(string outputPath, string databaseName);
    Task WriteBackupAsync(string filePath, DatabaseBackup backup);
    Task<DatabaseBackup> ReadBackupAsync(string filePath);
    IEnumerable<string> GetBackupFiles(string inputPath, string? specificDatabase);
}