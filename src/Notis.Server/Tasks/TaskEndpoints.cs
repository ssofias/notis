using Microsoft.AspNetCore.Http.HttpResults;
using Notis.Shared.Tasks;

namespace Notis.Server.Tasks;

public static class TaskEndpoints
{
    // Kalles fra Program.cs: app.MapTaskEndpoints();
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks");

        group.MapPost("/", CreateTaskAsync);
        group.MapGet("/", ListTasksAsync);

        return app;
    }

    // ASP.NET leser CreateTaskRequest fra JSON-en i forespørselen,
    // og henter ITaskRepository og TimeProvider fra tjenestene i Program.cs.
    private static async Task<Results<Created<TaskDto>, Ok<TaskDto>, ValidationProblem>> CreateTaskAsync(
        CreateTaskRequest request,
        ITaskRepository repository,
        TimeProvider time)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.Id == Guid.Empty)
        {
            errors["Id"] = ["Id must not be empty."];
        }

        if (!TaskTitle.TryNormalize(request.Title, out string title))
        {
            errors["Title"] = ["Title must contain visible text and be at most 200 characters."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        // Tidspunktet settes her på serveren, i UTC. Klienten kan ikke sende det.
        var task = new TaskDto(request.Id, title, time.GetUtcNow());

        if (await repository.TryAddAsync(task))
        {
            return TypedResults.Created($"/api/tasks/{task.Id}", task);
        }

        // Id-en fantes fra før, for eksempel etter dobbel Enter. Den første versjonen vinner.
        // Oppgaver kan ikke slettes ennå (skive 8), så den lagrede oppgaven finnes alltid her.
        var existing = await repository.GetByIdAsync(task.Id)
            ?? throw new InvalidOperationException($"Task {task.Id} was reported as existing but was not found.");

        return TypedResults.Ok(existing);
    }

    private static async Task<Ok<IReadOnlyList<TaskDto>>> ListTasksAsync(ITaskRepository repository)
    {
        var tasks = await repository.ListAsync();

        return TypedResults.Ok(tasks);
    }
}
