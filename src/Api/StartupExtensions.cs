using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Middleware;
using Application;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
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
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        builder.Services.AddCors(options => options.AddPolicy(
            "open",
            policy => policy
                .WithOrigins([builder.Configuration["ApiUrl"] ?? "https://localhost:7000"])
                .AllowAnyMethod()
                .SetIsOriginAllowed(pol => true)
                .AllowAnyHeader()
                .AllowCredentials()
        ));


        builder.Services.AddOpenApi(options => { options.AddSchemaTransformer<EnumSchemaTransformer>(); });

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

public sealed class EnumSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonPropertyInfo == null) return Task.CompletedTask;

        if (context.JsonPropertyInfo.PropertyType.IsEnum)
        {
            schema.Type = "string";
            schema.Format = null;

            var enumNames = Enum.GetNames(context.JsonTypeInfo.Type);
            schema.Enum.Clear();

            foreach (var name in enumNames) schema.Enum.Add(new Microsoft.OpenApi.Any.OpenApiString(name));
        }

        return Task.CompletedTask;
    }
}
