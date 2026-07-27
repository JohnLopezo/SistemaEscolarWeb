using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.ViewComponents;

/// <summary>
/// Genera el menú lateral (sidebar) con los módulos que el usuario tiene permiso
/// de ver, agrupados por categoría y ordenados por el campo Orden.
///
/// Se usa desde _Layout.cshtml con:
///     @await Component.InvokeAsync("MenuLateral")
/// </summary>
public class MenuLateralViewComponent : ViewComponent
{
    private readonly SistemaEscolarContext _db;

    public MenuLateralViewComponent(SistemaEscolarContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Si no está autenticado, no mostramos nada.
        if (User.Identity?.IsAuthenticated != true)
            return View(new MenuLateralModel());

        // Leer el claim "Modulos" que se pobló en el login (Módulo 2 · CuentaController)
        var claim = ((ClaimsPrincipal)User).FindFirstValue("Modulos") ?? "";
        var moduloIds = claim
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s, out var n) ? n : 0)
            .Where(n => n > 0)
            .ToHashSet();

        // Si no tiene ningún ID (cookie vieja del Módulo 1, por ejemplo),
        // devolvemos menú vacío. El usuario debería cerrar sesión y volver a
        // entrar; el filtro dinámico también lo detectará.
        if (moduloIds.Count == 0)
            return View(new MenuLateralModel());

        // Traer los módulos permitidos, ordenados
        var modulos = await _db.Modulos
            .AsNoTracking()
            .Where(m => moduloIds.Contains(m.Id) && m.Activo)
            .OrderBy(m => m.Orden)
            .ToListAsync();

        // Agrupar por categoría, respetando el orden
        var categorias = modulos
            .GroupBy(m => m.Categoria ?? "Otros")
            .Select(g => new CategoriaMenu
            {
                Nombre = g.Key,
                Modulos = g.OrderBy(m => m.Orden).ToList()
            })
            .ToList();

        // Detectar controlador activo para marcar el link con clase "active"
        var controladorActivo = ViewContext.RouteData.Values["controller"]?.ToString() ?? "";

        var modelo = new MenuLateralModel
        {
            Categorias = categorias,
            ControladorActivo = controladorActivo
        };

        return View(modelo);
    }
}

// -----------------------------------------------------------------------------
// Modelos para la vista del componente
// -----------------------------------------------------------------------------
public class MenuLateralModel
{
    public List<CategoriaMenu> Categorias { get; set; } = new();
    public string ControladorActivo { get; set; } = "";
}

public class CategoriaMenu
{
    public string Nombre { get; set; } = "";
    public List<Modulo> Modulos { get; set; } = new();
}
