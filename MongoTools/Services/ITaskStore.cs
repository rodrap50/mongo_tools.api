using MongoTools.Models;

namespace MongoTools.Services;

public interface ITaskStore
{
    void AddTask(MongoTask task);
    MongoTask? GetTask(string id);
    void UpdateTask(string id, Action<MongoTask> updateAction);
    IEnumerable<MongoTask> GetAllTasks();
}
