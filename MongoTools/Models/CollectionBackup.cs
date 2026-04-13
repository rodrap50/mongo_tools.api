namespace MongoTools.Models;

public class CollectionBackup
{
    public string CollectionName { get; set; } = string.Empty;
    public List<string> Documents { get; set; } = [];

}