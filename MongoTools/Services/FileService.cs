namespace MongoTools.Services;
using Models;
public class FileService : IFileService
{
    public void EnsureDirectoryExists(string path) => Directory.CreateDirectory(path);

    public string GenerateBackupFileName(string outputPath, string databaseName) =>
        Path.Combine(outputPath, $"{databaseName}_{DateTime.UtcNow:yyyyMMddHHmmss}.json");

    public async Task WriteBackupAsync(string filePath, DatabaseBackup backup)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(backup, new System.Text.Json.JsonSerializerOptions { WriteIndented = false });
        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<DatabaseBackup> ReadBackupAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);
        return System.Text.Json.JsonSerializer.Deserialize<DatabaseBackup>(json) 
               ?? throw new InvalidOperationException($"Failed to deserialize backup file: {filePath}");
    }

    public IEnumerable<string> GetBackupFiles(string inputPath, string? specificDatabase)
    {
        if (!Directory.Exists(inputPath))
            throw new DirectoryNotFoundException($"Input path not found: {inputPath}");

        var pattern = string.IsNullOrEmpty(specificDatabase) ? "*.json" : $"{specificDatabase}_*.json";
        return Directory.GetFiles(inputPath, pattern);
    }
}