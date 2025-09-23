using Microsoft.EntityFrameworkCore;
using WishList_Backend.Data;
using WishList_Backend.Services;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Конфигурация для Railway
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

// Сервисы
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// База данных
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");

if (!string.IsNullOrEmpty(connectionString))
{
    try
    {
        var databaseUri = new Uri(connectionString);
        var userInfo = databaseUri.UserInfo.Split(':');

        connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = databaseUri.Host,
            Port = databaseUri.Port,
            Username = userInfo[0],
            Password = userInfo[1],
            Database = databaseUri.LocalPath.TrimStart('/'),
            SslMode = SslMode.Require,
            TrustServerCertificate = true,
            Pooling = true,
            Timeout = 30
        }.ToString();

        Console.WriteLine("✅ DATABASE_URL parsed successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error parsing DATABASE_URL: {ex.Message}");
        connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    }
}

// Fallback на локальную строку подключения
if (string.IsNullOrEmpty(connectionString))
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    Console.WriteLine("⚠️ Using local connection string");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Сервисы приложения
builder.Services.AddScoped<IListItemService, ListItemService>();

// CORS - ИСПРАВЛЕННЫЙ КОД
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Миграции базы данных - ИСПРАВЛЕННЫЙ КОД
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await dbContext.Database.MigrateAsync(); // ПРАВИЛЬНОЕ ИМЯ МЕТОДА
        Console.WriteLine("✅ Database migrations applied successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Database migration failed: {ex.Message}");
    }
}

// Middleware - ИСПРАВЛЕННЫЙ КОД
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll"); // ПРАВИЛЬНЫЕ КАВЫЧКИ
app.UseAuthorization();
app.MapControllers(); // ПРАВИЛЬНОЕ ИМЯ МЕТОДА

// Health checks - ИСПРАВЛЕННЫЙ КОД
app.MapGet("/", () => Results.Ok(new
{
    message = "WishList API is running!",
    timestamp = DateTime.UtcNow,
    endpoints = new[] {
        "GET /api/listitems - Получить все желания",
        "POST /api/listitems - Добавить желание",
        "DELETE /api/listitems/{id} - Удалить желание"
    }
}));

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/test-db", async (AppDbContext context) =>
{
    try
    {
        var canConnect = await context.Database.CanConnectAsync();
        return Results.Ok(new
        {
            database = "Connected",
            canConnect = canConnect
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Database connection failed: {ex.Message}");
    }
});

app.MapPost("/seed", async (AppDbContext context) =>
{
    var items = new[]
    {
        new ListItem { Description = "Тестовое желание 1" },
        new ListItem { Description = "Тестовое желание 2" },
        new ListItem { Description = "Тестовое желание 3" }
    };

    context.ListItems.AddRange(items);
    await context.SaveChangesAsync();

    return Results.Ok("Тестовые данные добавлены");
});

Console.WriteLine($"🚀 Server starting on port {port}");
app.Run();