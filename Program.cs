using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// Conexión PostgreSQL
builder.Services.AddDbContext<SistemaEscolarContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("SistemaEscolarConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();