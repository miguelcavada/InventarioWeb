using InventarioWeb.Api.Endpoints;
using InventarioWeb.Application.Services;
using InventarioWeb.Infrastructure.Data;
using InventarioWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== CORS =====
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

if (!builder.Environment.IsDevelopment() && allowedOrigins.Length == 0)
{
    throw new InvalidOperationException(
        "Falta la configuracion 'Cors:AllowedOrigins'. Define las URLs del cliente Blazor en produccion " +
        "(por ejemplo, la variable de entorno 'Cors__AllowedOrigins__0=https://app.ejemplo.com').");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins) // Origenes permitidos del cliente Blazor
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Content-Disposition")
              .AllowCredentials();
    });

    // Pol�tica m�s permisiva para desarrollo
    options.AddPolicy("DevPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Content-Disposition");
    });
});

// ===== BASE DE DATOS MYSQL =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Falta la cadena de conexion 'ConnectionStrings:DefaultConnection'. " +
        "En desarrollo ejecuta 'dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"...\"'; " +
        "en produccion define la variable de entorno 'ConnectionStrings__DefaultConnection'.");
}
var serverVersion = ServerVersion.AutoDetect(connectionString); // Cambia seg�n tu versi�n de MySQL

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, serverVersion, mySqlOptions =>
    {
        mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null
        );
    })
);

// ===== IDENTITY =====
// IMPORTANTE: AddIdentity debe registrarse ANTES de AddAuthentication/AddJwtBearer.
// AddIdentity configura por defecto los esquemas de cookie (Identity.Application);
// si se registra después, sobrescribe el esquema Bearer y los endpoints [Authorize]
// dejan de aceptar el token JWT.
builder.Services.AddIdentity<InventarioWeb.Core.Entities.ApplicationUser, InventarioWeb.Core.Entities.ApplicationRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ===== JWT =====
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Falta la configuracion 'Jwt:Key' o tiene menos de 32 caracteres. " +
        "En desarrollo ejecuta 'dotnet user-secrets set \"Jwt:Key\" \"...\"'; " +
        "en produccion define la variable de entorno 'Jwt__Key' con una clave aleatoria de al menos 32 caracteres.");
}

var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "InventarioAPI",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "InventarioApp",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();

// ===== SWAGGER =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Sistema de Inventario",
        Version = "v1",
        Description = "API REST para gesti�n de inventario con JWT"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingrese el token JWT: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
});

// ===== SERVICIOS =====
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IConsignacionService, ConsignacionService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IAlmacenService, AlmacenService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IUnidadMedidaService, UnidadMedidaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IGraficoService, GraficoService>();
builder.Services.AddScoped<IHistorialPrecioService, HistorialPrecioService>();
builder.Services.AddScoped<IConversionService, ConversionService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IIdentitySeedService, IdentitySeedService>();
builder.Services.AddScoped<IConversionLoaderService, ConversionLoaderService>();

var app = builder.Build();

// ===== CORS MIDDLEWARE =====
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevPolicy"); // Desarrollo: permitir todo
}
else
{
    app.UseCors("BlazorPolicy"); // Producci�n: solo Blazor
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ===== MIDDLEWARE =====
// En desarrollo el cliente Blazor consume la API por HTTP; redirigir a HTTPS
// rompe las llamadas cuando no hay puerto HTTPS configurado.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

// ===== INICIALIZAR BD =====
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    await DatabaseInitializer.MigrateAsync(context, logger);

    var seedService = scope.ServiceProvider.GetRequiredService<IIdentitySeedService>();
    await seedService.SeedAsync();
}

// ===== ENDPOINTS =====
app.MapAuthEndpoints();
app.MapProductosEndpoints();
app.MapMovimientosEndpoints();
app.MapAlmacenesEndpoints();
app.MapConsignacionesEndpoints();
app.MapCategoriasEndpoints();
app.MapProveedoresEndpoints();
app.MapUnidadesMedidaEndpoints();
app.MapDashboardEndpoints();
app.MapGraficosEndpoints();
app.MapHistorialPreciosEndpoints();
app.MapConversionesEndpoints();
app.MapUsuariosEndpoints();
app.MapReportesEndpoints();

//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

//app.MapGet("/weatherforecast", () =>
//{
//    var forecast = Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast")
//.WithOpenApi();

app.Run();

//internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
//{
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
//}
