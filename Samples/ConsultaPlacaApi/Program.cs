var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => {
    var message = Environment.GetEnvironmentVariable("MESSAGE") ?? "Message not set";
    var version = Environment.GetEnvironmentVariable("VERSION") ?? "Message not set";

    return Results.Json(new {
        status = "OK",
        message,
        version,
        machine = Environment.MachineName,
        timestamp = DateTime.UtcNow
    });
});

app.Run();
