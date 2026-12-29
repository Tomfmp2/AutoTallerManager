using System.Security.Cryptography;
using System.Text;
using Api.Errors;
using Api.Health;
using Api.Security;
using Application;
using Application.Abstractions;
using Infrastructure;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

const string CorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(configuration);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    options.InvalidModelStateResponseFactory = _ =>
        new BadRequestObjectResult(new ApiError("Los datos enviados no son válidos.")));
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("base de datos");
builder.Services.AddRequestLimits(configuration);

var jwt = configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();
var generatedJwtKey = string.IsNullOrWhiteSpace(jwt.Key);
if (generatedJwtKey)
    jwt.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(JwtOptions.MinimumKeyBytes));
else if (Encoding.UTF8.GetByteCount(jwt.Key) < JwtOptions.MinimumKeyBytes)
    throw new InvalidOperationException($"Jwt__Key debe tener al menos {JwtOptions.MinimumKeyBytes} caracteres.");
builder.Services.AddSingleton(Microsoft.Extensions.Options.Options.Create(jwt));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = jwt.SigningKey,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.FromSeconds(30)
    });
builder.Services.AddScoped<IAuthorizationHandler, WorkshopChiefHandler>();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.WorkshopChief, policy => policy.RequireAuthenticatedUser().AddRequirements(new WorkshopChiefRequirement()));

// En producción y en Docker la web y la API comparten dirección: solo hace falta para otro dominio.
var origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy =>
    policy.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AutoTallerManager API",
        Version = "v1",
        Description = "El recorrido de un vehículo por el taller: cita, diagnóstico, cotización, pago, reparación y entrega."
    });
    var bearer = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega el token que devuelve /api/auth/login.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearer);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = [] });
});

var app = builder.Build();

if (generatedJwtKey)
    app.Logger.LogWarning("Jwt__Key no está definida: se usa una clave que solo dura hasta que se reinicie el servidor.");

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<DbInitializer>().InitializeAsync();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(CorsPolicy);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health").DisableRateLimiting();

app.Run();

public partial class Program;
