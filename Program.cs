// Program.cs
using Microsoft.EntityFrameworkCore;
using simpleBackend.Data;
using simpleBackend.Models;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Конфигурация PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("PostgreSQLConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Настройка pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Создаем базу и добавляем тестовые данные
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Гарантируем что база создана
    context.Database.EnsureCreated();

    // Добавляем тестовые данные если таблица пустая
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Ноутбук", Price = 999.99m, Category = "Электроника" },
            new Product { Name = "Компьютерная мышь", Price = 19.99m, Category = "Электроника" }
        );
        context.SaveChanges();
    }
}

app.Run();