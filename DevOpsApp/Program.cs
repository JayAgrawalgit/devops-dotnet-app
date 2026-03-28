var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "🚀 DevOps .NET App Running");

app.Run();
