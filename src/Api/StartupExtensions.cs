using System.Text.Json;
using Api.Middleware;
using Application;
using Persistence;
using Scalar.AspNetCore;

namespace Api;

public static class StartupExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddApplicationServices();
        builder.Services.AddPersistenceServices(builder.Configuration);

        builder.Services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

        builder.Services.AddCors(options => options.AddPolicy(
                    "open",
                    policy => policy
                    .WithOrigins([builder.Configuration["ApiUrl"] ?? "https://localhost:7000"])
                    .AllowAnyMethod()
                    .SetIsOriginAllowed(pol => true)
                    .AllowAnyHeader()
                    .AllowCredentials()
                    ));


        builder.Services.AddOpenApi();

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseCors("open");
        app.UseHttpsRedirection();
        app.MapControllers();
        app.UseCustomExceptionHandler();
        app.MapOpenApi();
        app.MapScalarApiReference();

        return app;
    }
}
