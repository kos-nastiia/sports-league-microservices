using Microsoft.EntityFrameworkCore;
using TeamsService.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TeamsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TeamsDatabase")));

builder.Services.AddHttpClient("PlayersService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("PlayersService:BaseUrl") ?? "https://localhost:7002/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable Swagger and Swagger UI for all environments so `/swagger` is always available when the app runs locally.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Teams Service API v1");
});

app.UseHttpsRedirection();

app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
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

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}