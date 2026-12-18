
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;
using TaskManager.API.Constants;
using TaskManager.API.Contracts;
using TaskManager.API.Filters;
using TaskManager.API.Middleware;
using TaskManager.Application;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Options;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        builder.Host.UseSerilog();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        string? connectionString = builder.Configuration
            .GetSection(HealthCheckConstants.DatabaseConfigSection)[HealthCheckConstants.ConnectionStringKey]
            ?? builder.Configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("PostgreSQL connection string is missing.");
        }

        builder.Services
            .AddHealthChecks()
            .AddNpgSql(
                connectionString: connectionString,
                name: HealthCheckConstants.PostgreSqlCheckName,
                failureStatus: HealthStatus.Unhealthy,
                tags: [HealthCheckConstants.DatabaseTag, HealthCheckConstants.ReadyTag]);

        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationActionFilter>();
        });

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        builder.Services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptionsAccessor) =>
            {
                JwtOptions jwtOptions = jwtOptionsAccessor.Value;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        builder.Services.AddAuthorization();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Task Manager API",
                Version = "v1"
            });

            options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Enter your JWT access token (Swagger adds 'Bearer ' automatically for HTTP Bearer).",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
            });
        });


        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<TaskManagerDbContext>();

            dbContext.Database.Migrate();
        }

        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.MapHealthChecks(HealthCheckConstants.LiveEndpoint, new HealthCheckOptions
        {
            Predicate = _ => false
        });

        app.MapHealthChecks(HealthCheckConstants.ReadyEndpoint, new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(HealthCheckConstants.ReadyTag),
            ResponseWriter = static async (context, report) =>
            {
                IHostEnvironment env = context.RequestServices.GetRequiredService<IHostEnvironment>();
                bool includeDetails = env.IsDevelopment();

                HealthCheckResponse response = new(
                    Status: report.Status.ToString(),
                    TotalDurationMs: report.TotalDuration.TotalMilliseconds,
                    Checks: report.Entries.Select(entry => new HealthCheckEntryResponse(
                        Name: entry.Key,
                        Status: entry.Value.Status.ToString(),
                        Description: includeDetails ? entry.Value.Description : null,
                        Error: includeDetails ? entry.Value.Exception?.Message : null)
                    ).ToArray()
                );

                await context.Response.WriteAsJsonAsync(response, context.RequestAborted);
            }
        });

        app.Run();
    }
}
