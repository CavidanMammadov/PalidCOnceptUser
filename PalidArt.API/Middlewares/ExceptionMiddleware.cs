using Microsoft.AspNetCore.Http.HttpResults;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.Internal;
using System.Net;
using System.Text.Json;

namespace PalidArt.API.Middlewares;

using ValidationException = FluentValidation.ValidationException;

public class ExceptionHandlingMiddleware
{
    // Controller cavabları ilə eyni format (camelCase)
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            if (!context.Response.HasStarted)
            {
                if (context.Response.StatusCode == 401)
                {
                    context.Response.ContentType = "application/json";
                    var response = Response<NoContent>.GetFailureResponse(
                        "Sistemə giriş tələb olunur.",
                        ["Sistemə giriş tələb olunur."],
                        401);
                    var json = JsonSerializer.Serialize(response, JsonOptions);
                    await context.Response.WriteAsync(json);
                }
                else if (context.Response.StatusCode == 403)
                {
                    context.Response.ContentType = "application/json";
                    var response = Response<NoContent>.GetFailureResponse(
                        "Forbidden",
                        ["Bu əməliyyat üçün icazəniz yoxdur."],
                        403);
                    var json = JsonSerializer.Serialize(response, JsonOptions);
                    await context.Response.WriteAsync(json);
                }
            }
        }
        catch (Exception ex)
        {
            var currentUserService = context.RequestServices.GetService<ICurrentUserService>();
            var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',').FirstOrDefault()
                         ?? context.Connection.RemoteIpAddress?.ToString();
            var user = currentUserService?.FullName
                       ?? context.User?.Identity?.Name
                       ?? context.Request.Headers["X-User"].FirstOrDefault()
                       ?? $"Guest IP:{ipAddress}";

            var method = context.Request.Method;
            var path = context.Request.Path;
            var query = context.Request.QueryString.ToString();

            var body = context.Items["RequestBody"] as string ?? "";

            _logger.LogError(ex, "🚨 Exception for user '{User}' while processing {Method} {Path}{Query}. Request body: {Body}", user, method, path, query, body.Length > 2000 ? body[..2000] + "...(truncated)" : body);

            context.Response.ContentType = "application/json";

            var (statusCode, message, errors) = ex switch
            {
                ValidationException validationEx => (400, "Validation failed", validationEx.Errors.Select(e => e.ErrorMessage).ToList()),

                //SmtpCommandException smtpEx => (502, "Failed to send email", [smtpEx.Message]),

                NotFoundException => (404, ex.Message, [ex.Message]),

                IBaseException baseEx => (baseEx.StatusCode, ex.Message, [ex.Message]),

                InvalidOperationException => (400, ex.Message, [ex.Message]),

                UnauthorizedAccessException => (401, ex.Message, [ex.Message]),

                // Kodda birbaşa "throw new Exception(mesaj)" ilə verilən istifadəçi xətaları
                _ when ex.GetType() == typeof(Exception) => (400, ex.Message, [ex.Message]),

                _ => (500, "Something went wrong", new List<string>())
            };

            // Layihənin daxili kodları (900+) body-də qalır, HTTP statusu isə standart olur
            context.Response.StatusCode = statusCode < 600 ? statusCode : 400;
            var response = Response<NoContent>.GetFailureResponse(message, errors, statusCode);

            var json = JsonSerializer.Serialize(response, JsonOptions);
            await context.Response.WriteAsync(json);
        }
    }
}
