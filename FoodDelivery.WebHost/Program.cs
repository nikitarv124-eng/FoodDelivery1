using Microsoft.EntityFrameworkCore;
using FoodDelivery.Infrastructure.EntityFramework;
using FoodDelivery.Application.Services.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Получение строки подключения
var connectionString = builder.Configuration.GetConnectionString("FoodDeliveryDb");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'FoodDeliveryDb' not found");
}

// Регистрация DbContext
builder.Services.AddDbContext<FoodDeliveryDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        // Указываем сборку миграций
        npgsqlOptions.MigrationsAssembly("FoodDelivery.Infrastructure.EntityFramework");

        // Повторные попытки подключения
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorCodesToAdd: null);
    });

    if (builder.Environment.IsDevelopment())
    {
        options.EnableDetailedErrors();
        options.EnableSensitiveDataLogging();
    }
});

// Регистрация AutoMapper (если используется)
builder.Services.AddAutoMapper(typeof(ApplicationProfile));

var app = builder.Build();

// Применение миграций при запуске
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FoodDeliveryDbContext>();
    await dbContext.Database.MigrateAsync();
}

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();