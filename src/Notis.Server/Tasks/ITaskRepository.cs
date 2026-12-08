using Notis.Shared.Tasks;

namespace Notis.Server.Tasks;

public interface ITaskRepository
{
    // Legger til oppgaven hvis ingen oppgave har samme Id.
    // Gir true hvis den ble lagt til, false hvis Id-en fantes fra før.
    // Da beholdes den første oppgaven uendret.
    Task<bool> TryAddAsync(TaskDto task);

    // Gir oppgaven med denne Id-en, eller null hvis den ikke finnes.
    Task<TaskDto?> GetByIdAsync(Guid id);

    // Gir alle oppgavene, sortert etter CreatedAt, nyeste først.
    Task<IReadOnlyList<TaskDto>> ListAsync();
}