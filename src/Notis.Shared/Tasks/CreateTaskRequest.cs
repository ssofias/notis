namespace Notis.Shared.Tasks;

public record CreateTaskRequest(
    Guid Id,
    string Title
);