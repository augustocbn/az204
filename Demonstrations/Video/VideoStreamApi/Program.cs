using Azure.Storage.Blobs;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------
// Serviços
// -------------------------------
builder.Services.AddControllers(); // necessário para usar o VideoController
builder.Services.AddOpenApi();

// Registrar BlobServiceClient via DI
var conn = builder.Configuration["AzureStorage:ConnectionString"];

if (string.IsNullOrWhiteSpace(conn))
{
    throw new InvalidOperationException(
        "AzureStorage:ConnectionString não encontrada no appsettings.json ou variáveis de ambiente."
    );
}

builder.Services.AddSingleton(new BlobServiceClient(conn));

var app = builder.Build();

// -------------------------------
// Pipeline
// -------------------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Mapeia Controllers (inclusive /video/…)
app.MapControllers();

// Endpoint padrão do template (WeatherForecast)
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm",
    "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

// Roda a aplicação
app.Run();


// -------------------------------
// Records
// -------------------------------
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
