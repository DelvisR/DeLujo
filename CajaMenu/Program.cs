using Blazored.LocalStorage;
using CajaMenu.Components;
using CajaMenu.Data;
using CajaMenu.Services;
using CajaMenu.Services.CajaMenu.Services;
using CajaMenu.States;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseKestrel(options =>
{
    // Configura los protocolos HTTP/1.1 y HTTP/2
    options.ConfigureEndpointDefaults(endpointOptions =>
    {
        endpointOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
    });

    //// Escuchar en todas las interfaces en el puerto 443 con HTTPS
    //options.ListenAnyIP(443, listenOptions =>
    //{
    //    listenOptions.UseHttps(); // Habilita HTTPS
    //});
});

// Configurar para que la aplicación pueda ejecutarse como servicio
if (Environment.UserInteractive == false)
{
    builder.Host.UseWindowsService();
}

builder.Services.AddDistributedMemoryCache();

// Configuración robusta de Data Protection
var keysDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CartaMenu", "DataProtection-Keys");
Directory.CreateDirectory(keysDirectory);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDirectory))
    .SetApplicationName("CartaMenu")
    .SetDefaultKeyLifetime(TimeSpan.FromDays(90));

builder.Services.Configure<AuthenticationSettings>(
    builder.Configuration.GetSection("Authentication"));

var authSettings = builder.Configuration
    .GetSection("Authentication")
    .Get<AuthenticationSettings>();

// Configuración de sesión con protección adicional
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "CartaMenu.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(authSettings?.CookieExpirationMinutes ?? 15);
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.IsEssential = true;
});


// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserSession, UserSession>();
builder.Services.AddAuthorizationCore();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/_blazor"))
                {
                    context.Response.StatusCode = 401; // Asegúrate de que las solicitudes Blazor reciban un 401
                }
                else
                {
                    context.Response.Redirect("/login");
                }
                return Task.CompletedTask;
            }
        };
        options.ExpireTimeSpan = TimeSpan.FromMinutes(authSettings?.CookieExpirationMinutes ?? 15); // o lo que necesites
        options.SlidingExpiration = true; // renueva con cada actividad
        //options.LoginPath = "/login"; // redirige si no está autenticado
        //options.AccessDeniedPath = "/no-autorizado"; // opcional
    });

// builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme); //14 min defecto

//builder.Services.AddScoped<AuthenticationMonitorService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

builder.Services.AddScoped<ICajaMenuService, CajaMenuService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<IDataPayByCardService, DataPayByCardService>();
builder.Services.AddScoped<ITipoMovimientoService, TipoMovimientoService>();
builder.Services.AddScoped<ITipoMonedaService, TipoMonedaService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add controller services
builder.Services.AddControllersWithViews();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomLeft;
    config.SnackbarConfiguration.VisibleStateDuration = 1000;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", b => b.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();
app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");
app.UseCookiePolicy();
app.UseStaticFiles();
app.UseRouting();

// Map controller routes
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Map Razor components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();