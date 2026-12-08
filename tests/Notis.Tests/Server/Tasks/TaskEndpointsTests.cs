using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Notis.Shared.Tasks;

namespace Notis.Tests.Server.Tasks;

// Integrasjonstester: hele serveren startes i minnet, og testene snakker med den over HTTP.
// xUnit lager et nytt objekt av klassen for hver test. Derfor får hver test sin egen server,
// sin egen tomme lagring og sin egen falske klokke.
public class TaskEndpointsTests : IDisposable
{
    private static readonly DateTimeOffset Start = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _time = new(Start);
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public TaskEndpointsTests()
    {
        // Bytter ut den ekte klokken med den falske. ConfigureTestServices kjører etter
        // Program.cs, og den siste registreringen vinner.
        _client = _factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddSingleton<TimeProvider>(_time)))
            .CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    // Test 5
    [Fact]
    public async Task Post_with_valid_title_returns_201_and_task_is_listed()
    {
        var request = new CreateTaskRequest(Guid.CreateVersion7(), "Les artikkel");

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal($"/api/tasks/{request.Id}", response.Headers.Location?.ToString());
        var created = await response.Content.ReadFromJsonAsync<TaskDto>();
        Assert.NotNull(created);
        Assert.Equal(request.Id, created.Id);
        Assert.Equal("Les artikkel", created.Title);

        var all = await _client.GetFromJsonAsync<TaskDto[]>("/api/tasks");
        var listed = Assert.Single(all!);
        Assert.Equal(created, listed);
    }

    // Test 6
    [Fact]
    public async Task Post_same_id_twice_returns_200_and_keeps_first()
    {
        var id = Guid.CreateVersion7();

        var first = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(id, "Les artikkel"));
        var second = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(id, "Noe annet"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var returned = await second.Content.ReadFromJsonAsync<TaskDto>();
        Assert.Equal("Les artikkel", returned?.Title);

        var all = await _client.GetFromJsonAsync<TaskDto[]>("/api/tasks");
        var listed = Assert.Single(all!);
        Assert.Equal("Les artikkel", listed.Title);
    }

    // Test 7
    [Fact]
    public async Task Post_with_empty_title_returns_400_and_stores_nothing()
    {
        var request = new CreateTaskRequest(Guid.CreateVersion7(), "   ");

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("Title", problem!.Errors.Keys);

        var all = await _client.GetFromJsonAsync<TaskDto[]>("/api/tasks");
        Assert.Empty(all!);
    }

    // Test 8
    [Fact]
    public async Task Post_with_empty_id_returns_400()
    {
        var request = new CreateTaskRequest(Guid.Empty, "Les artikkel");

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("Id", problem!.Errors.Keys);
    }

    // Test 9
    [Fact]
    public async Task List_returns_newest_first()
    {
        var older = new CreateTaskRequest(Guid.CreateVersion7(), "Først");
        var newer = new CreateTaskRequest(Guid.CreateVersion7(), "Etterpå");

        var olderResponse = await _client.PostAsJsonAsync("/api/tasks", older);
        _time.Advance(TimeSpan.FromHours(1));
        var newerResponse = await _client.PostAsJsonAsync("/api/tasks", newer);
        var all = await _client.GetFromJsonAsync<TaskDto[]>("/api/tasks");

        Assert.Equal(HttpStatusCode.Created, olderResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, newerResponse.StatusCode);
        Assert.NotNull(all);
        Assert.Equal([newer.Id, older.Id], all.Select(task => task.Id));
        Assert.Equal(Start.AddHours(1), all[0].CreatedAt);
        Assert.Equal(Start, all[1].CreatedAt);
    }

    // Test 10
    [Fact]
    public async Task Created_at_is_set_by_server_in_utc()
    {
        // Om serveren ved en feil brukte lokal tid, ville svaret fått +01:00.
        _time.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Oslo"));
        var id = Guid.CreateVersion7();
        // Rå JSON, så vi kan prøve å sende med en egen createdAt. Den skal ignoreres.
        var json = $$"""{"id":"{{id}}","title":"Les artikkel","createdAt":"2000-01-01T00:00:00+05:00"}""";

        var response = await _client.PostAsync(
            "/api/tasks", new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TaskDto>();
        Assert.NotNull(created);
        Assert.Equal(Start, created.CreatedAt);
        Assert.Equal(TimeSpan.Zero, created.CreatedAt.Offset);
    }

    // Ekstra (1.5): serveren normaliserer tittelen selv, uansett hva klienten har gjort.
    [Fact]
    public async Task Post_trims_title()
    {
        var request = new CreateTaskRequest(Guid.CreateVersion7(), "  Les artikkel  ");

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TaskDto>();
        Assert.Equal("Les artikkel", created?.Title);
    }

    // Ekstra (1.5): for lang tittel avvises og kuttes ikke i stillhet.
    [Fact]
    public async Task Post_with_201_characters_returns_400()
    {
        var request = new CreateTaskRequest(Guid.CreateVersion7(), new string('a', 201));

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var all = await _client.GetFromJsonAsync<TaskDto[]>("/api/tasks");
        Assert.Empty(all!);
    }
}
