using EduApoyos.Api.Middlewares;
using EduApoyos.Application;
using EduApoyos.Domain.Entities;
using EduApoyos.Infrastructure;
using EduApoyos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar Servicios de Capas (Application e Infrastructure)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

// 2. Registrar Controladores y Endpoints
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });

// 3. Configurar CORS para permitir comunicación con el Frontend (React 18 + Vite)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin() // En producción limitar al dominio del frontend
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 4. Configurar Autenticación JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var secretKey = jwtSettings.GetValue<string>("Secret") ?? "EduApoyosSuperSecretSecurityKey1234567890!";

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.GetValue<string>("Issuer") ?? "EduApoyosAPI",
        ValidAudience = jwtSettings.GetValue<string>("Audience") ?? "EduApoyosClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 5. Configurar Swagger con Soporte para Tokens JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EduApoyos API",
        Version = "v1",
        Description = "API del Sistema de Gestión de Apoyos Económicos (EduApoyos)"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Ingrese el token JWT en el formato: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document),
            new List<string>()
        }
    });
});

var app = builder.Build();

// 6. Configurar el Pipeline de HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EduApoyos API v1");
    });
}

// Middleware Global de Excepciones (ProblemDetails)
app.UseMiddleware<ProblemDetailsMiddleware>();

app.UseHttpsRedirection();

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 7. Migrar y Alimentar la Base de Datos automáticamente al levantar
app.Logger.LogInformation("Entorno actual de la aplicación: {Environment}", app.Environment.EnvironmentName);
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<Usuario>>();
        
        await DbSeeder.SeedAsync(context, passwordHasher, app.Logger);
        app.Logger.LogInformation("Base de datos migrada y alimentada correctamente.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Ocurrió un error al migrar o alimentar la base de datos.");
    }
}

app.Run();

// Necesario para pruebas de integración (WebApplicationFactory)
public partial class Program { }
