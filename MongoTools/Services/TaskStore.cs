using System.Collections.Concurrent;
using MongoTools.Models;

namespace MongoTools.Services;

public class TaskStore : ITaskStore
{
    private readonly ConcurrentDictionary<string, MongoTask> _tasks = new();

    public void AddTask(MongoTask task) => _tasks[task.Id] = task;

    public MongoTask? GetTask(string id) => _tasks.GetValueOrDefault(id);

    public void UpdateTask(string id, Action<MongoTask> updateAction)
    {
        if (_tasks.TryGetValue(id, out var task))
        {
            updateAction(task);
        }
    }

    public IEnumerable<MongoTask> GetAllTasks() => _tasks.Values.OrderByDescending(t => t.CreatedAt);
}
