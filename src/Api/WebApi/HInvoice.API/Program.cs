using HInvoice.API.Middleware;
using HInvoice.Application;
using HInvoice.Common.Authorization;
using HInvoice.Infrastructure;
using HInvoice.Persistence.Persistence;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
const string DefaultCorsPolicy = "DefaultCorsPolicy";

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                     ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy(DefaultCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
builder.Services.AddPermissionAuthorization();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment()) { app.MapOpenApi(); }

if (!app.Environment.IsProduction()) { app.UseHttpsRedirection(); }

app.UseCors(DefaultCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<HInvoiceDbContext>();

    int retryCount = 0;
    const int maxRetries = 15;

    while (retryCount < maxRetries)
    {
        try
        {
            logger.LogInformation("Veritabanı kontrol ediliyor (Deneme {Count}/{Max})...", retryCount + 1, maxRetries);
            
            await context.Database.MigrateAsync(); 
            await DbInitializer.SeedAsync(context);
            
            logger.LogInformation("Veritabanı hazır ve tablolar güncel.");
            break; 
        }
        catch (Exception ex)
        {
            retryCount++;
            if (retryCount >= maxRetries)
            {
                logger.LogCritical(ex, "Veritabanına bağlanılamadı. Uygulama başlatılamıyor.");
                throw;
            }

            logger.LogWarning("SQL Server henüz hazır değil, 3 saniye sonra tekrar denenecek...");
            await Task.Delay(3000);
        }
    }
}

app.Run();