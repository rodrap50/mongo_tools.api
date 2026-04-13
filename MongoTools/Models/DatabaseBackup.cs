namespace MongoTools.Models;

public class DatabaseBackup
{
    public string DatabaseName { get; set; } = string.Empty;
    public List<CollectionBackup> Collections { get; set; } = [];
}