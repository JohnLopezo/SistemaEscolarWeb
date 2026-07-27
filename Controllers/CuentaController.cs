using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Services;
using SistemaEscolarWeb.ViewModels;

namespace SistemaEscolarWeb.Controllers;

/// <summary>
/// Controlador de autenticación. Contiene las únicas acciones públicas del
/// sistema; todo lo demás requiere sesión (política global en Program.cs).
/// </summary>
[AllowAnonymous]
public class CuentaController : Controller
{
    private readonly IAuthService _auth;

    public CuentaController(IAuthService auth)
    {
        _auth = auth;
    }

    // ---------------------------------------------------------------------
    // GET: /Cuenta/Login
    // ---------------------------------------------------------------------
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Si ya está autenticado, no tiene caso mostrar la pantalla de login
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // ---------------------------------------------------------------------
    // POST: /Cuenta/Login
    // ---------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var resultado = await _auth.AutenticarAsync(modelo.Usuario.Trim(), modelo.Password, ip);

        if (!resultado.Exito || resultado.Usuario is null)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "Error de autenticación.");
            return View(modelo);
        }

        // Construir los claims que viajarán en la cookie
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, resultado.Usuario.Id.ToString()),
            new(ClaimTypes.Name,           resultado.Usuario.Usuario1),
            new(ClaimTypes.Email,          resultado.Usuario.Correo ?? string.Empty),
            new(ClaimTypes.Role,           resultado.Usuario.Rol?.Nombre ?? "SINROL"),
            new("RolId",                   resultado.Usuario.Rolid?.ToString() ?? "0")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var props = new AuthenticationProperties
        {
            IsPersistent = modelo.RememberMe,
            ExpiresUtc = modelo.RememberMe
                                ? DateTimeOffset.UtcNow.AddDays(14)
                                : DateTimeOffset.UtcNow.AddHours(8),
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

        // Si el usuario debe cambiar contraseña (semilla o forzado por admin), lo forzamos
        if (resultado.DebeCambiarPassword)
        {
            TempData["Aviso"] = "Debes cambiar tu contraseña temporal antes de continuar.";
            return RedirectToAction(nameof(CambiarPassword));
        }

        // Redirección segura (bloqueo de open-redirect)
        if (!string.IsNullOrEmpty(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
            return Redirect(modelo.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    // ---------------------------------------------------------------------
    // POST: /Cuenta/Logout
    // ---------------------------------------------------------------------
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(idClaim, out var userId))
            await _auth.RegistrarAccesoAsync(userId, "LOGOUT",
                HttpContext.Connection.RemoteIpAddress?.ToString());

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // ---------------------------------------------------------------------
    // GET: /Cuenta/CambiarPassword
    // ---------------------------------------------------------------------
    [HttpGet]
    [Authorize]
    public IActionResult CambiarPassword() => View();

    // ---------------------------------------------------------------------
    // POST: /Cuenta/CambiarPassword
    // ---------------------------------------------------------------------
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId)) return Forbid();

        var ok = await _auth.CambiarPasswordAsync(userId, modelo.PasswordActual, modelo.PasswordNueva);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "La contraseña actual es incorrecta.");
            return View(modelo);
        }

        // Forzar re-login con la nueva contraseña
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Aviso"] = "Contraseña actualizada correctamente. Inicia sesión de nuevo.";
        return RedirectToAction(nameof(Login));
    }

    // ---------------------------------------------------------------------
    // GET: /Cuenta/AccessDenied
    // ---------------------------------------------------------------------
    [HttpGet]
    public IActionResult AccessDenied() => View();
}
