using System.Collections.Concurrent;
using Notis.Shared.Tasks;

namespace Notis.Server.Tasks;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskDto> _tasks = new();

    public Task<bool> TryAddAsync(TaskDto task)
    {
        bool added = _tasks.TryAdd(task.Id, task);
        return Task.FromResult(added);
    }

    public Task<TaskDto?> GetByIdAsync(Guid id)
    {
        TaskDto? task = _tasks.GetValueOrDefault(id);
        return Task.FromResult(task);
    }

    public Task<IReadOnlyList<TaskDto>> ListAsync()
    {
        IReadOnlyList<TaskDto> list = _tasks.Values
            .OrderByDescending(task => task.CreatedAt)
            .ToList();
        return Task.FromResult(list);
    }
}