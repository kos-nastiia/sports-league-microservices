using Microsoft.EntityFrameworkCore;
using PlayersService.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. ДОДАНО: Реєстрація контролерів у DI-контейнері (Обов'язково для Web API)
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PlayersDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PlayersDatabase")));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Players Service API v1");
});

app.UseHttpsRedirection();

// 2. ДОДАНО: Підтримка маршрутизації та маппінг контролерів
app.UseRouting();
app.UseAuthorization(); // Знадобиться, якщо у майбутньому додаси авторизацію

// Зв'язуємо наші контролери (включаючи новий PlayersController) з конвеєром запитів
app.MapControllers();

// Старий код погоди (WeatherForecast) видалено, щоб Swagger залишався чистим лише з гравцями!

app.Run();