using System.Net;
using System.Text.Json;
using Application.Exceptions;
using Domain.Common.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Middleware;

public class ExceptionHandlerMiddleware(RequestDelegate next, IOptions<JsonOptions> jsonOptions)
{
    private readonly RequestDelegate _next = next;
    private readonly JsonSerializerOptions _jsonOptions = jsonOptions.Value.JsonSerializerOptions;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await ConvertException(context, ex);
        }
    }

    private Task ConvertException(HttpContext context, Exception ex)
    {
        var statusCode = HttpStatusCode.InternalServerError;

        context.Response.ContentType = "application/json";

        var result = string.Empty;
        var traceId = GetTraceId(context);

        switch (ex)
        {
            case NotFoundException:
                statusCode = HttpStatusCode.NotFound;
                break;
            case ValidationException validationException:
                statusCode = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new ErrorResponse { Errors = validationException.Errors });
                break;
            case ConflictException:
                statusCode = HttpStatusCode.Conflict;
                break;
        }

        context.Response.StatusCode = (int)statusCode;


        if (result == string.Empty)
            result = JsonSerializer.Serialize(new ErrorResponse { Errors = [ex.Message], TraceId = traceId },
                _jsonOptions);

        return context.Response.WriteAsync(result);
    }

    private static string GetTraceId(HttpContext context)
    {
        return context.TraceIdentifier;
    }
}