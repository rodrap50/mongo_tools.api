namespace MongoTools.Models;

public class MongoTask
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty; // "Backup" or "Restore"
    public MongoTaskStatus Status { get; set; } = MongoTaskStatus.Pending;
    public string? Error { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public string? ResultPath { get; set; }
}
