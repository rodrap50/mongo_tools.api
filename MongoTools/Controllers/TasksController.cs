using Microsoft.AspNetCore.Mvc;
using MongoTools.Models;
using MongoTools.Services;

namespace MongoTools.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(IMongoBackupService backupService, ITaskStore taskStore) : ControllerBase
{
    [HttpPost("backup")]
    public IActionResult CreateBackupTask([FromBody] BackupRequest request)
    {
        var task = new MongoTask { Type = "Backup" };
        taskStore.AddTask(task);

        // Run in background
        _ = backupService.BackupAsync(task.Id, request.ConnectionString, request.SpecificDatabase, request.OutputPath);

        return AcceptedAtAction(nameof(GetTaskState), new { id = task.Id }, task);
    }

    [HttpPost("restore")]
    public IActionResult CreateRestoreTask([FromBody] RestoreRequest request)
    {
        var task = new MongoTask { Type = "Restore" };
        taskStore.AddTask(task);

        // Run in background
        _ = backupService.RestoreAsync(task.Id, request.ConnectionString, request.SpecificDatabase, request.InputPath);

        return AcceptedAtAction(nameof(GetTaskState), new { id = task.Id }, task);
    }

    [HttpGet("{id}")]
    public IActionResult GetTaskState(string id)
    {
        var task = taskStore.GetTask(id);
        return task == null ? NotFound() : Ok(task);
    }

    [HttpGet]
    public IActionResult GetAllTasks() => Ok(taskStore.GetAllTasks());
}

public record BackupRequest(string ConnectionString, string OutputPath, string? SpecificDatabase = null);
public record RestoreRequest(string ConnectionString, string InputPath, string? SpecificDatabase = null);
