using Notis.Server.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

// Singleton: én lagring for hele appen. Med AddScoped ville hver forespørsel fått en ny, tom lagring.
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

// Den ekte klokken. Testene bytter den ut med en falsk klokke.
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

// Serverer Blazor-filene fra Notis.Client, slik at grensesnitt og API ligger på samme domene (beslutning 8).
app.UseBlazorFrameworkFiles();
app.MapStaticAssets();

app.MapHealthChecks("/health");
app.MapTaskEndpoints();

// Alle andre adresser går til Blazor, som tar seg av navigasjonen i nettleseren.
app.MapFallbackToFile("index.html");

app.Run();

// Gjør Program synlig for integrasjonstestene (WebApplicationFactory).
public partial class Program;
