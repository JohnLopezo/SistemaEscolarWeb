using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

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

    // Solo activar detalles en desarrollo
    if (builder.Environment.IsDevelopment())
    {
        options.EnableDetailedErrors();
        options.EnableSensitiveDataLogging();
    }
});

// El contexto necesita saber el proveedor para elegir el SQL correcto
// en OnModelCreating (defaults, tipos de columnas, etc.)
SistemaEscolarContext.DatabaseProvider = databaseProvider;

builder.Services.AddControllersWithViews();

// Sesión (útil para login más adelante)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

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
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
