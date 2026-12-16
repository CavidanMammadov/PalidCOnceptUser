using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PalidArt.API;
using PalidArt.API.Middlewares;
using PalidArt.BL;
using PalidArt.Core.Entities.Common;
using PalidArt.Core.Entities.Identity;
using PalidArt.DAL.Context;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var _corsAllowAny = "allowAnyPolicy";

// Qonaq səbəti cookie ilə işləyir: cookie üçün front ünvanları Cors:AllowedOrigins-də sadalanmalıdır
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(_corsAllowAny, policy =>
    {
        policy.AllowAnyMethod().AllowAnyHeader();

        if (allowedOrigins.Length > 0)
            policy.WithOrigins(allowedOrigins).AllowCredentials();
        else
            policy.AllowAnyOrigin();
    });
});

// Açıq (tokensiz) yazma endpoint-ləri üçün spam limiti: bir IP-dən dəqiqədə
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    foreach (var (policy, limit) in new[] { ("checkout", 5), ("otp", 5), ("forms", 5) })
    {
        options.AddPolicy(policy, http => RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) }));
    }
});

// BÜTÜN JSON VƏ CONTROLLER KONFİQURASİYALARINI BİR YERDƏ BİRLƏŞDİRDİK:
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<PalidArtDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }));

builder.Services.AddServices(builder.Configuration);
builder.Services.AddFluentValidation();
builder.Services.AddJwt(builder.Configuration);

builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

// Swagger-i tək bir yerdə, təhlükəsiz konfiqurasiya edirik:
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PalidArt API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste only JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // XML şərh sətrini try-catch içinə alırıq ki, hostinqdə fayl tapılmasa belə proqram çökməsin:
    try
    {
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    }
    catch
    {
        // Hostinqdə XML oxunmasa bile Swagger işləməyə davam edəcək
    }
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PalidArt API v1");
});

app.UseStaticFiles();
app.UseCors(_corsAllowAny);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/", () => Results.Ok(new
{
    Message = "PalidConcept API is running",
    Environment = app.Environment.EnvironmentName,
    Time = DateTime.UtcNow
}));

app.MapControllers();

app.Run();
