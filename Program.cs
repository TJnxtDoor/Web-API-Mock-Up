var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllers();
builder.Services.AddSingleton<ContosoPizza.Services.PizzaService>();

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

app.Run();
