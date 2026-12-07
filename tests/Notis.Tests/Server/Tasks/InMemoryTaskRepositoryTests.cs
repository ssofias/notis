using Notis.Server.Tasks;
using Notis.Shared.Tasks;

namespace Notis.Tests.Server.Tasks;

public class InMemoryTaskRepositoryTests
{
    [Fact]
    public async Task TryAddAsync_with_new_task_returns_true_and_lists_it()
    {
        var repository = new InMemoryTaskRepository();
        var createdAt = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskDto(Guid.CreateVersion7(), "Les artikkel", createdAt);

        bool added = await repository.TryAddAsync(task);
        var all = await repository.ListAsync();

        Assert.True(added);
        Assert.Single(all);
        Assert.Equal(task, all[0]);
    }
}