using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;
using SistemaEscolarWeb.Filters;
using System;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────
//  Selección dinámica del proveedor de base de datos
//  Se controla desde appsettings.json con la clave "DatabaseProvider"
//  Valores válidos:  "SqlServer"  |  "PostgreSql"
// ─────────────────────────────────────────────────────────────
var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";

builder.Services.AddDbContext<SistemaEscolarContext>(options =>
{
    switch (databaseProvider)
    {
        case "PostgreSql":
            var pgConn = builder.Configuration.GetConnectionString("PostgreSqlConnection")
                         ?? throw new InvalidOperationException(
                             "No se encontró la cadena de conexión 'PostgreSqlConnection' en appsettings.json.");
            options.UseNpgsql(pgConn);
            break;
        case "SqlServer":
        default:
            var sqlConn = builder.Configuration.GetConnectionString("SqlServerConnection")
                          ?? throw new InvalidOperationException(
                              "No se encontró la cadena de conexión 'SqlServerConnection' en appsettings.json.");
            options.UseSqlServer(sqlConn);
            break;
    }

    if (builder.Environment.IsDevelopment())
    {
        options.EnableDetailedErrors();
        // options.EnableSensitiveDataLogging(); // logs muy verbosos - activar solo para debug
    }
});

SistemaEscolarContext.DatabaseProvider = databaseProvider;

// [MÓDULO 1] MVC con política de autorización GLOBAL (autenticación)
// [MÓDULO 2] + Filtro de autorización dinámica (permisos por módulo)
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));

    // Añade el filtro dinámico como filtro global.
    // Se resuelve por DI (service type), no como instancia.
    options.Filters.Add<AutorizacionDinamicaFilter>();
});

// Sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// [MÓDULO 1] Autenticación por cookies
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.LogoutPath = "/Cuenta/Logout";
        options.AccessDeniedPath = "/Cuenta/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Cookie.Name = "SistemaEscolar.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

        //Cuando pongas el sistema en producción con HTTPS real, edita Program.cs y cambia:
        //options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        //por:
        //options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

builder.Services.AddAuthorization();

// [MÓDULO 1] Servicios de aplicación
builder.Services.AddScoped<IAuthService, AuthService>();

// [MÓDULO 2] Servicios de autorización dinámica
builder.Services.AddScoped<IPermisosService, PermisosService>();
builder.Services.AddScoped<IUserScopeService, UserScopeService>();
builder.Services.AddScoped<AutorizacionDinamicaFilter>();
builder.Services.AddScoped<ISesionesService, SesionesService>();
// [MÓDULO 4] Gestión de usuarios
builder.Services.AddScoped<IUsuariosService, UsuariosService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

// ⚠️ ORDEN CRÍTICO: Authentication ANTES de Authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();