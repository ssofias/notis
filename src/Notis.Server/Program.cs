var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

// Serverer Blazor-filene fra Notis.Client, slik at grensesnitt og API ligger på samme domene (beslutning 8).
app.UseBlazorFrameworkFiles();
app.MapStaticAssets();

app.MapHealthChecks("/health");

// Alle andre adresser går til Blazor, som tar seg av navigasjonen i nettleseren.
app.MapFallbackToFile("index.html");

app.Run();

// Gjør Program synlig for integrasjonstestene (WebApplicationFactory).
public partial class Program;
