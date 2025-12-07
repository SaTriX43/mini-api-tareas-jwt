using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog; // Necesario para Serilog
using System;
using Mini_API_de_Tareas_con_JWT.Middleware;
using Microsoft.EntityFrameworkCore;
using Mini_API_de_Tareas_con_JWT.Models;
using Mini_API_de_Tareas_con_JWT.Services.AutenticacionServiceCarpeta;
using Mini_API_de_Tareas_con_JWT.DALs.AutenticacionRepositoryCarpeta;
using Mini_API_de_Tareas_con_JWT.Services;
using Mini_API_de_Tareas_con_JWT.Services.TareaServiceCarpeta;
using Mini_API_de_Tareas_con_JWT.DALs.TareaRepositoryCarpeta;
using Mini_API_de_Tareas_con_JWT.DALs.UsuarioRepositoryCarpeta;
// =================================================================
// 1. CONFIGURACIÓN INICIAL DE SERILOG (Fuera del try-catch para manejar fallos de inicio)
// =================================================================

// Construir la configuración externa para Serilog antes de crear el WebApplicationBuilder
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    // Carga archivos de entorno (ej: appsettings.Development.json)
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
    .Build();

// Crear el Logger basado en la configuración de appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

try
{
    // Loguear el inicio de la aplicación
    Log.Information("Starting web application host...");

    var builder = WebApplication.CreateBuilder(args);

    // 2. INYECTAR SERILOG EN EL HOST
    // Indica a .NET que use Serilog para el logging en todo el host
    builder.Host.UseSerilog();

    // =================================================================
    // 3. CONFIGURACIÓN DEL TOKEN (Lectura de appsettings.json)
    // =================================================================
    // Usamos builder.Configuration ya que Serilog ya inyectó la configuración
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var key = jwtSettings["Key"] ?? throw new InvalidOperationException("Jwt:Key no configurada en appsettings.json.");
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

    // 4. REGISTRO DE SERVICIOS
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddScoped<IAutenticacionService, AutenticacionService>();
    builder.Services.AddScoped<IAutenticacionRepository, AutenticacionRepository>();
    builder.Services.AddScoped<IJwtService, JwtService>();

    builder.Services.AddScoped<ITareaService, TareaService>();
    builder.Services.AddScoped<ITareaRepository, TareaRepository>();

    builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

    builder.Services.AddAuthorization();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    // =================================================================
    // 5. CONFIGURACIÓN DEL PIPELINE
    // =================================================================

    app.UseMiddleware<ManejadorErroresGlobales>();
    // 5.1 Serilog Middleware para registrar peticiones HTTP (Debe ir temprano)
    app.UseSerilogRequestLogging();

    // Flujo de Desarrollo (Swagger)
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    // 5.2 AUTHENTICATION (Primero)
    app.UseAuthentication();

    // 5.3 AUTHORIZATION (Segundo)
    app.UseAuthorization();

    // 5.4 Mapeo de Endpoints
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    // Captura cualquier error ocurrido antes de que el host se inicie completamente
    Log.Fatal(ex, "Host terminated unexpectedly.");
}
finally
{
    // Asegura que todos los logs pendientes se escriban antes de que la aplicación termine
    Log.CloseAndFlush();
}