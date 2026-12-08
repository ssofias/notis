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

    [Fact]
    public async Task TryAddAsync_with_existing_id_returns_false_and_keeps_first()
    {
        var repository = new InMemoryTaskRepository();
        var id = Guid.CreateVersion7();
        var createdAt = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
        var first = new TaskDto(id, "Les artikkel", createdAt);
        var second = new TaskDto(id, "Noe annet", createdAt);

        await repository.TryAddAsync(first);
        bool addedAgain = await repository.TryAddAsync(second);
        var all = await repository.ListAsync();

        Assert.False(addedAgain);
        Assert.Single(all);
        Assert.Equal(first, all[0]);
    }

    [Fact]
    public async Task GetByIdAsync_with_existing_id_returns_task()
    {
        var repository = new InMemoryTaskRepository();
        var createdAt = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskDto(Guid.CreateVersion7(), "Les artikkel", createdAt);
        await repository.TryAddAsync(task);

        var found = await repository.GetByIdAsync(task.Id);

        Assert.Equal(task, found);
    }

    [Fact]
    public async Task GetByIdAsync_with_unknown_id_returns_null()
    {
        var repository = new InMemoryTaskRepository();

        var found = await repository.GetByIdAsync(Guid.CreateVersion7());

        Assert.Null(found);
    }

    [Fact]
    public async Task ListAsync_returns_newest_first()
    {
        var repository = new InMemoryTaskRepository();
        var middle = new TaskDto(Guid.CreateVersion7(), "Midten",
            new DateTimeOffset(2026, 12, 7, 11, 0, 0, TimeSpan.Zero));
        var oldest = new TaskDto(Guid.CreateVersion7(), "Eldst",
            new DateTimeOffset(2026, 12, 7, 10, 0, 0, TimeSpan.Zero));
        var newest = new TaskDto(Guid.CreateVersion7(), "Nyest",
            new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero));

        await repository.TryAddAsync(middle);
        await repository.TryAddAsync(oldest);
        await repository.TryAddAsync(newest);
        var all = await repository.ListAsync();

        Assert.Equal(newest, all[0]);
        Assert.Equal(middle, all[1]);
        Assert.Equal(oldest, all[2]);
    }

    [Fact]
    public async Task TryAddAsync_with_same_id_in_parallel_adds_only_one()
    {
        var repository = new InMemoryTaskRepository();
        var id = Guid.CreateVersion7();
        var createdAt = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

        var attempts = Enumerable.Range(0, 100)
            .Select(i => Task.Run(() =>
                repository.TryAddAsync(new TaskDto(id, $"Forsøk {i}", createdAt))));
        bool[] results = await Task.WhenAll(attempts);
        var all = await repository.ListAsync();

        Assert.Single(results, added => added);
        Assert.Single(all);
    }
}