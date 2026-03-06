using System.Text;
using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.Abstractions.Services;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Services;
using HInvoice.Domain.Entities.Identity;
using HInvoice.Infrastructure.Services;
using HInvoice.Persistence.Persistence;
using HInvoice.Persistence.Persistence.Interceptors;
using HInvoice.Persistence.Repositories.Identity;
using HInvoice.Persistence.Repositories.Invoice;
using HInvoice.Persistence.Repositories.Lookup;
using HInvoice.Persistence.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace HInvoice.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        services.AddDbContext<HInvoiceDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>();

            options
                .UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);

                    sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                })
                .AddInterceptors(interceptor);

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging()
                       .EnableDetailedErrors();
            }
        });

        services.AddScoped<DbContext>(sp => sp.GetRequiredService<HInvoiceDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<ILookupRepository, LookupRepository>();

        services.AddIdentityCore<User>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<Role>()
            .AddSignInManager<SignInManager<User>>()
            .AddEntityFrameworkStores<HInvoiceDbContext>()
            .AddDefaultTokenProviders();

        var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>()
            ?? throw new InvalidOperationException("'JwtSettings' section not found in configuration.");

        if (jwtSettings.Key.Length < 32)
            throw new InvalidOperationException(
                "JwtSettings.Key must be at least 32 characters long (256-bit minimum for HMAC-SHA256).");

        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        services.AddMemoryCache();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = !environment.IsDevelopment();
                options.SaveToken = false;

                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key)),

                    ClockSkew = TimeSpan.Zero,

                    NameClaimType = "name",
                    RoleClaimType = "role"
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userManager = context.HttpContext.RequestServices
                            .GetRequiredService<UserManager<User>>();
                        var cache = context.HttpContext.RequestServices
                            .GetRequiredService<IMemoryCache>();

                        var userIdClaim = context.Principal?.FindFirst(
                            Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub)?.Value;

                        if (string.IsNullOrEmpty(userIdClaim) ||
                            !Guid.TryParse(userIdClaim, out var userId))
                        {
                            context.Fail("Invalid subject claim.");
                            return;
                        }

                        var tokenStamp = context.Principal?.FindFirst("security_stamp")?.Value;
                        if (string.IsNullOrEmpty(tokenStamp))
                        {
                            context.Fail("Missing security stamp claim.");
                            return;
                        }

                        var cacheKey = $"ss_{userId}";
                        if (!cache.TryGetValue(cacheKey, out string? currentStamp))
                        {
                            var user = await userManager.FindByIdAsync(userId.ToString());
                            currentStamp = user?.SecurityStamp;

                            cache.Set(cacheKey, currentStamp,
                                new MemoryCacheEntryOptions
                                {
                                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                                });
                        }

                        if (currentStamp != tokenStamp)
                        {
                            context.Fail("Security stamp mismatch. Please log in again.");
                        }
                    },

                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception is SecurityTokenExpiredException)
                        {
                            context.Response.Headers.Append("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}
