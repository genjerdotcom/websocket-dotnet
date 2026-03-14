using Microsoft.Extensions.Logging.Console;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole(opt => opt.FormatterName = "fancyJson")
               .AddConsoleFormatter<FancyJsonFormatter, ConsoleFormatterOptions>();
builder.Logging.SetMinimumLevel(LogLevel.Trace);

// Services
builder.Services.AddSingleton<ConnectionManager>();
builder.Services.AddScoped<SocketHandler>();
var app = builder.Build();

app.UseMiddleware<RequestMiddleware>();
app.UseWebSockets(new WebSocketOptions { KeepAliveInterval = TimeSpan.FromMinutes(2) });
app.MapWebSocketEndpoints();

app.MapGet("/", () => "Server is Running!");

app.Run();