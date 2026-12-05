using System.Globalization;
using Blazored.Toast;
using InventarioWeb.BlazorApp;
using InventarioWeb.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// Misma configuración regional que el servidor para que los montos se muestren igual.
var culture = CultureInfo.GetCultureInfo("es-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL de la API con JWT (InventarioWeb.Api). Se puede cambiar en wwwroot/appsettings.json.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5242";

// Servicios Blazored
builder.Services.AddBlazoredToast();

// Autenticación
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<AuthMessageHandler>();

// HttpClient apuntando a la API, con el handler que adjunta el Bearer
builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<AuthMessageHandler>();
    handler.InnerHandler = new HttpClientHandler();
    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

// Infraestructura del cliente
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<DescargaService>();

// Servicios de API
builder.Services.AddScoped<IProductoApiService, ProductoApiService>();
builder.Services.AddScoped<ICategoriaApiService, CategoriaApiService>();
builder.Services.AddScoped<IAlmacenApiService, AlmacenApiService>();
builder.Services.AddScoped<IUnidadMedidaApiService, UnidadMedidaApiService>();
builder.Services.AddScoped<IProveedorApiService, ProveedorApiService>();
builder.Services.AddScoped<IMovimientoApiService, MovimientoApiService>();
builder.Services.AddScoped<IConsignacionApiService, ConsignacionApiService>();
builder.Services.AddScoped<IDashboardApiService, DashboardApiService>();
builder.Services.AddScoped<IGraficoApiService, GraficoApiService>();
builder.Services.AddScoped<IHistorialPrecioApiService, HistorialPrecioApiService>();
builder.Services.AddScoped<IConversionApiService, ConversionApiService>();
builder.Services.AddScoped<IUsuarioApiService, UsuarioApiService>();
builder.Services.AddScoped<IReporteApiService, ReporteApiService>();

await builder.Build().RunAsync();
