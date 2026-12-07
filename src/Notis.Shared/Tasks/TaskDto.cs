namespace Notis.Shared.Tasks;

public record TaskDto(
    Guid Id,
    string Title,
    DateTimeOffset CreatedAt
);