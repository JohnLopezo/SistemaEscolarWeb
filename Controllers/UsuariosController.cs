using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Helpers;
using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;
using SistemaEscolarWeb.ViewModels;

namespace SistemaEscolarWeb.Controllers;

// =============================================================================
// UsuariosController · Módulo 4 · CRUD + Wizard
// -----------------------------------------------------------------------------
// REEMPLAZA COMPLETO el archivo Controllers/UsuariosController.cs anterior.
// Mantiene todas las acciones del Submódulo 4.1 y agrega las 6 acciones del
// wizard: Wizard (paso 1), WizardPaso2, WizardPaso3, WizardConfirmar,
// WizardFinalizar, más WizardAtras para navegación hacia atrás.
// =============================================================================
public class UsuariosController : Controller
{
    private readonly SistemaEscolarContext _db;
    private readonly IUsuariosService _usuarios;
    private readonly ILogger<UsuariosController> _log;

    private const int ROL_ADMIN_ID       = 1;
    private const int ROL_DOCENTE_ID     = 2;
    private const int ROL_ALUMNO_ID      = 3;
    private const int ROL_CAJERO_ID      = 4;
    private const int ROL_COORDINADOR_ID = 5;

    private const string PASSWORD_DEFAULT = "Cambiar123$";
    private const string WIZARD_KEY = "WizardUsuario";

    public UsuariosController(
        SistemaEscolarContext db,
        IUsuariosService usuarios,
        ILogger<UsuariosController> log)
    {
        _db = db;
        _usuarios = usuarios;
        _log = log;
    }

    // =========================================================================
    // ============ LISTADO / EDICIÓN / RESET / BITÁCORA (sin cambios) ==========
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar = null, int? rolId = null, string? estado = "todos")
    {
        var query = _db.Usuarios
            .Include(u => u.Rol)
            .Include(u => u.Usuarioalumno).ThenInclude(ua => ua!.Alumno)
            .Include(u => u.Usuariomaestro).ThenInclude(um => um!.Maestro)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var t = buscar.Trim().ToLower();
            query = query.Where(u =>
                u.Usuario1.ToLower().Contains(t) ||
                (u.Correo != null && u.Correo.ToLower().Contains(t)));
        }

        if (rolId.HasValue)
            query = query.Where(u => u.Rolid == rolId.Value);

        var ahora = DateTime.Now;
        switch (estado?.ToLower())
        {
            case "activos":
                query = query.Where(u => u.Activo == true
                                      && (u.Bloqueadohasta == null || u.Bloqueadohasta <= ahora));
                break;
            case "inactivos":
                query = query.Where(u => u.Activo != true);
                break;
            case "bloqueados":
                query = query.Where(u => u.Bloqueadohasta != null && u.Bloqueadohasta > ahora);
                break;
        }

        var lista = await query.OrderBy(u => u.Usuario1).ToListAsync();

        var filas = lista.Select(u =>
        {
            string? nombreReal = null;
            if (u.Usuarioalumno?.Alumno is not null)
            {
                var a = u.Usuarioalumno.Alumno;
                nombreReal = $"{a.Nombre} {a.Apellidopaterno} {a.Apellidomaterno}".Replace("  ", " ").Trim();
            }
            else if (u.Usuariomaestro?.Maestro is not null)
            {
                var m = u.Usuariomaestro.Maestro;
                nombreReal = $"{m.Nombre} {m.Apellidopaterno} {m.Apellidomaterno}".Replace("  ", " ").Trim();
            }

            return new UsuarioRow
            {
                Id                  = u.Id,
                Usuario             = u.Usuario1,
                Correo              = u.Correo,
                RolId               = u.Rolid,
                RolNombre           = u.Rol?.Nombre,
                Activo              = u.Activo == true,
                EstaBloqueado       = u.Bloqueadohasta.HasValue && u.Bloqueadohasta.Value > ahora,
                BloqueadoHasta      = u.Bloqueadohasta,
                IntentosFallidos    = u.Intentosfallidos,
                DebeCambiarPassword = u.Debecambiarpassword,
                FechaUltimoAcceso   = u.Fechaultimoacceso,
                FechaCreacion       = u.Fechacreacion ?? DateTime.MinValue,
                NombreReal          = nombreReal
            };
        }).ToList();

        var totalUsu   = await _db.Usuarios.CountAsync();
        var totalAct   = await _db.Usuarios.CountAsync(u =>
            u.Activo == true && (u.Bloqueadohasta == null || u.Bloqueadohasta <= ahora));
        var totalInact = await _db.Usuarios.CountAsync(u => u.Activo != true);
        var totalBloq  = await _db.Usuarios.CountAsync(u =>
            u.Bloqueadohasta != null && u.Bloqueadohasta > ahora);

        var roles = await _db.Roles
            .OrderBy(r => r.Id)
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text  = r.Nombre,
                Selected = r.Id == rolId
            })
            .ToListAsync();

        var modelo = new UsuariosListadoViewModel
        {
            Usuarios        = filas,
            Buscar          = buscar,
            RolId           = rolId,
            Estado          = estado,
            Roles           = roles,
            TotalUsuarios   = totalUsu,
            TotalActivos    = totalAct,
            TotalInactivos  = totalInact,
            TotalBloqueados = totalBloq
        };
        return View(modelo);
    }

    // --- EDIT (sin cambios respecto al Submódulo 4.1) ---
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();

        var modelo = new UsuarioFormViewModel
        {
            Id      = u.Id,
            Usuario = u.Usuario1,
            Correo  = u.Correo ?? "",
            RolId   = u.Rolid ?? 0,
            Activo  = u.Activo == true
        };
        await CargarRolesAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UsuarioFormViewModel modelo)
    {
        var u = await _db.Usuarios.FindAsync(modelo.Id);
        if (u is null) return NotFound();

        if (await _usuarios.ExisteCorreoAsync(modelo.Correo, modelo.Id))
            ModelState.AddModelError(nameof(modelo.Correo), "Ya existe otro usuario con ese correo.");

        if (u.Rolid == ROL_ADMIN_ID && u.Activo == true
            && (!modelo.Activo || modelo.RolId != ROL_ADMIN_ID))
        {
            var admins = await _usuarios.ContarAdminsActivosAsync();
            if (admins <= 1)
                ModelState.AddModelError(string.Empty,
                    "No puedes desactivar o cambiar el rol del último administrador activo.");
        }

        var yoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        if (yoId == u.Id && u.Rolid != modelo.RolId)
            ModelState.AddModelError(nameof(modelo.RolId), "No puedes cambiar tu propio rol.");

        if (!ModelState.IsValid)
        {
            await CargarRolesAsync(modelo);
            return View(modelo);
        }

        await _usuarios.ActualizarAsync(modelo.Id, modelo.Correo, modelo.RolId, modelo.Activo);
        TempData["Ok"] = $"Usuario '{u.Usuario1}' actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // --- ToggleActivo / Desbloquear / ResetPassword / Bitacora ---
    // (sin cambios respecto al Submódulo 4.1)

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActivo(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();

        if (u.Rolid == ROL_ADMIN_ID && u.Activo == true)
        {
            var admins = await _usuarios.ContarAdminsActivosAsync();
            if (admins <= 1)
            {
                TempData["Error"] = "No puedes desactivar al último administrador del sistema.";
                return RedirectToAction(nameof(Index));
            }
        }

        var yoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        if (yoId == u.Id)
        {
            TempData["Error"] = "No puedes desactivar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }

        u.Activo = !(u.Activo == true);
        u.Securitystamp = Guid.NewGuid().ToString("N");
        await _db.SaveChangesAsync();

        TempData["Ok"] = u.Activo == true
            ? $"Cuenta de '{u.Usuario1}' activada."
            : $"Cuenta de '{u.Usuario1}' desactivada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desbloquear(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        await _usuarios.DesbloquearAsync(id);
        TempData["Ok"] = $"Cuenta de '{u.Usuario1}' desbloqueada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        return View(new ResetPasswordViewModel { UsuarioId = u.Id, UsuarioNombre = u.Usuario1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel modelo)
    {
        var u = await _db.Usuarios.FindAsync(modelo.UsuarioId);
        if (u is null) return NotFound();

        string passwordFinal = modelo.OpcionPassword switch
        {
            "generada" => PasswordGenerator.Generar(),
            "manual"   => modelo.PasswordManual ?? "",
            _          => PASSWORD_DEFAULT
        };

        if (modelo.OpcionPassword == "manual" &&
            (string.IsNullOrWhiteSpace(passwordFinal) || passwordFinal.Length < 8))
        {
            ModelState.AddModelError(nameof(modelo.PasswordManual),
                "La contraseña manual debe tener al menos 8 caracteres.");
            modelo.UsuarioNombre = u.Usuario1;
            return View(modelo);
        }

        await _usuarios.ResetearPasswordAsync(u.Id, passwordFinal);
        return View("ResetPasswordResultado", new ResetPasswordResultadoViewModel
        {
            UsuarioId     = u.Id,
            UsuarioNombre = u.Usuario1,
            PasswordNueva = passwordFinal
        });
    }

    [HttpGet]
    public async Task<IActionResult> Bitacora(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();

        var registros = await _usuarios.ObtenerBitacoraAsync(u.Id, 100);
        return View(new BitacoraUsuarioViewModel
        {
            UsuarioId      = u.Id,
            UsuarioNombre  = u.Usuario1,
            TotalRegistros = registros.Count,
            Registros = registros.Select(b => new BitacoraEntry
            {
                Id     = b.Id,
                Fecha  = b.Fechaacceso ?? DateTime.MinValue,
                Ip     = b.Ip,
                Accion = b.Accion ?? ""
            }).ToList()
        });
    }

    // =========================================================================
    // ============================ WIZARD DE ALTA =============================
    // =========================================================================

    // ---------------------------------------------------------------------
    // Redirigir "Create" al wizard (compatibilidad con enlaces existentes)
    // ---------------------------------------------------------------------
    [HttpGet]
    public IActionResult Create() => RedirectToAction(nameof(Wizard));

    // ---------------------------------------------------------------------
    // PASO 1 · Datos básicos
    // ---------------------------------------------------------------------
    [HttpGet]
    public IActionResult Wizard()
    {
        // Al entrar limpio, borramos cualquier estado previo del wizard
        TempData.Remove(WIZARD_KEY);

        return View("WizardPaso1", new WizardPaso1ViewModel { Activo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Wizard(WizardPaso1ViewModel modelo)
    {
        // Validaciones de unicidad
        if (await _usuarios.ExisteUsuarioAsync(modelo.Usuario))
            ModelState.AddModelError(nameof(modelo.Usuario), "Ya existe un usuario con ese nombre.");

        if (await _usuarios.ExisteCorreoAsync(modelo.Correo))
            ModelState.AddModelError(nameof(modelo.Correo), "Ya existe un usuario con ese correo.");

        if (modelo.OpcionPassword == "manual"
            && (string.IsNullOrWhiteSpace(modelo.PasswordManual) || modelo.PasswordManual.Length < 8))
        {
            ModelState.AddModelError(nameof(modelo.PasswordManual),
                "La contraseña manual debe tener al menos 8 caracteres.");
        }

        if (!ModelState.IsValid)
            return View("WizardPaso1", modelo);

        // Guardar estado y avanzar al Paso 2
        var estado = new WizardEstado
        {
            Usuario        = modelo.Usuario.Trim(),
            Correo         = modelo.Correo.Trim(),
            Activo         = modelo.Activo,
            OpcionPassword = modelo.OpcionPassword,
            PasswordManual = modelo.PasswordManual
        };
        GuardarEstado(estado);

        return RedirectToAction(nameof(WizardPaso2));
    }

    // ---------------------------------------------------------------------
    // PASO 2 · Selección visual de rol
    // ---------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> WizardPaso2()
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));

        // Cargar cards de roles con estadísticas
        var rolesRaw = await _db.Roles.OrderBy(r => r.Id).ToListAsync();
        var conteoUsuarios = await _db.Usuarios
            .Where(u => u.Activo == true && u.Rolid != null)
            .GroupBy(u => u.Rolid!.Value)
            .Select(g => new { RolId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.RolId, x => x.Total);

        var cards = rolesRaw.Select(r => new RolCard
        {
            Id                       = r.Id,
            Nombre                   = r.Nombre,
            Descripcion              = r.Descripcion,
            Icono                    = IconoRol(r.Id),
            ColorHex                 = ColorRol(r.Id),
            TotalUsuariosConEsteRol  = conteoUsuarios.GetValueOrDefault(r.Id, 0),
            RequiereVinculacion      = RequiereVinculacion(r.Id)
        }).ToList();

        var modelo = new WizardPaso2ViewModel
        {
            Roles = cards,
            RolSeleccionadoId = estado.RolId > 0 ? estado.RolId : null,
            UsuarioResumen = $"{estado.Usuario} · {estado.Correo}"
        };
        return View("WizardPaso2", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> WizardPaso2(int rolSeleccionadoId)
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));

        var rol = await _db.Roles.FindAsync(rolSeleccionadoId);
        if (rol is null)
        {
            TempData["Error"] = "El rol seleccionado no es válido.";
            return RedirectToAction(nameof(WizardPaso2));
        }

        estado.RolId     = rol.Id;
        estado.RolNombre = rol.Nombre;
        // Al cambiar de rol, resetear vinculaciones del paso 3
        estado.AlumnoId    = null;
        estado.MaestroId   = null;
        estado.CarrerasIds = new List<int>();
        GuardarEstado(estado);

        // Si el rol NO requiere vinculación (ADMIN, CAJERO), saltar al paso final
        if (!RequiereVinculacion(rol.Id))
            return RedirectToAction(nameof(WizardConfirmar));

        return RedirectToAction(nameof(WizardPaso3));
    }

    // ---------------------------------------------------------------------
    // PASO 3 · Vinculación contextual
    // ---------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> WizardPaso3(string? buscar = null, bool soloSinVincular = true)
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));
        if (!RequiereVinculacion(estado.RolId)) return RedirectToAction(nameof(WizardConfirmar));

        var modelo = new WizardPaso3ViewModel
        {
            RolId            = estado.RolId,
            RolResumen       = estado.RolNombre,
            UsuarioResumen   = $"{estado.Usuario} · {estado.Correo}",
            Buscar           = buscar,
            SoloSinVincular  = soloSinVincular,
            AlumnoSeleccionadoId       = estado.AlumnoId,
            MaestroSeleccionadoId      = estado.MaestroId,
            CarrerasSeleccionadasIds   = estado.CarrerasIds
        };

        if (estado.RolId == ROL_ALUMNO_ID)
        {
            modelo.TipoVinculacion = "alumno";
            await CargarAlumnosAsync(modelo, buscar, soloSinVincular);
        }
        else if (estado.RolId == ROL_DOCENTE_ID)
        {
            modelo.TipoVinculacion = "maestro";
            await CargarMaestrosAsync(modelo, buscar, soloSinVincular);
        }
        else if (estado.RolId == ROL_COORDINADOR_ID)
        {
            modelo.TipoVinculacion = "carrera";
            await CargarCarrerasAsync(modelo, buscar);
        }

        return View("WizardPaso3", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult WizardPaso3(int? alumnoId, int? maestroId, List<int>? carrerasIds)
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));

        estado.AlumnoId    = alumnoId;
        estado.MaestroId   = maestroId;
        estado.CarrerasIds = carrerasIds ?? new List<int>();
        GuardarEstado(estado);

        return RedirectToAction(nameof(WizardConfirmar));
    }

    // ---------------------------------------------------------------------
    // Confirmación · Vista de resumen antes de crear
    // ---------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> WizardConfirmar()
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));

        // Enriquecer resumen con nombres reales para mostrar
        ViewBag.NombreVinculado = await ObtenerNombreVinculadoAsync(estado);

        return View("WizardConfirmar", estado);
    }

    // ---------------------------------------------------------------------
    // Finalizar · Crea el usuario y aplica las vinculaciones
    // ---------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> WizardFinalizar()
    {
        var estado = ObtenerEstado();
        if (estado is null) return RedirectToAction(nameof(Wizard));

        // Última validación defensiva
        if (await _usuarios.ExisteUsuarioAsync(estado.Usuario)
            || await _usuarios.ExisteCorreoAsync(estado.Correo))
        {
            TempData["Error"] = "El usuario o correo ya está en uso.";
            return RedirectToAction(nameof(Wizard));
        }

        // Determinar contraseña
        string password = estado.OpcionPassword switch
        {
            "generada" => PasswordGenerator.Generar(),
            "manual"   => estado.PasswordManual ?? PASSWORD_DEFAULT,
            _          => PASSWORD_DEFAULT
        };

        // Crear usuario
        var nuevo = await _usuarios.CrearAsync(
            estado.Usuario, estado.Correo, estado.RolId, estado.Activo, password);

        // Aplicar vinculaciones según rol
        if (estado.RolId == ROL_ALUMNO_ID && estado.AlumnoId.HasValue)
        {
            _db.Usuarioalumnos.Add(new Usuarioalumno
            {
                Usuarioid = nuevo.Id,
                Alumnoid  = estado.AlumnoId.Value
            });
        }
        else if (estado.RolId == ROL_DOCENTE_ID && estado.MaestroId.HasValue)
        {
            _db.Usuariomaestros.Add(new Usuariomaestro
            {
                Usuarioid = nuevo.Id,
                Maestroid = estado.MaestroId.Value
            });
        }
        else if (estado.RolId == ROL_COORDINADOR_ID && estado.CarrerasIds.Count > 0)
        {
            foreach (var carreraId in estado.CarrerasIds)
            {
                _db.Coordinadorcarreras.Add(new Coordinadorcarrera
                {
                    Usuarioid       = nuevo.Id,
                    Carreraid       = carreraId,
                    Fechaasignacion = DateTime.Now,
                    Activo          = true
                });
            }
        }

        await _db.SaveChangesAsync();

        // Limpiar estado del wizard
        TempData.Remove(WIZARD_KEY);

        // Redirigir a la pantalla clásica de "Usuario creado" que muestra la contraseña
        return RedirectToAction(nameof(Creado), new { id = nuevo.Id, password });
    }

    // ---------------------------------------------------------------------
    // Vista final que muestra la contraseña temporal (sin cambios)
    // ---------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Creado(int id, string password)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();

        return View(new UsuarioCreadoViewModel
        {
            UsuarioId        = u.Id,
            UsuarioNombre    = u.Usuario1,
            PasswordTemporal = password
        });
    }

    // =========================================================================
    // ============================== HELPERS ==================================
    // =========================================================================

    private async Task CargarRolesAsync(UsuarioFormViewModel modelo)
    {
        modelo.Roles = await _db.Roles
            .OrderBy(r => r.Id)
            .Select(r => new SelectListItem
            {
                Value    = r.Id.ToString(),
                Text     = r.Nombre,
                Selected = r.Id == modelo.RolId
            })
            .ToListAsync();
    }

    private void GuardarEstado(WizardEstado estado)
    {
        TempData[WIZARD_KEY] = JsonSerializer.Serialize(estado);
        TempData.Keep(WIZARD_KEY);
    }

    private WizardEstado? ObtenerEstado()
    {
        if (!TempData.TryGetValue(WIZARD_KEY, out var raw) || raw is null)
            return null;

        TempData.Keep(WIZARD_KEY);
        return JsonSerializer.Deserialize<WizardEstado>(raw.ToString()!);
    }

    private static bool RequiereVinculacion(int rolId) =>
        rolId is ROL_ALUMNO_ID or ROL_DOCENTE_ID or ROL_COORDINADOR_ID;

    private static string IconoRol(int rolId) => rolId switch
    {
        ROL_ADMIN_ID       => "ti-shield-lock",
        ROL_DOCENTE_ID     => "ti-chalkboard",
        ROL_ALUMNO_ID      => "ti-school",
        ROL_CAJERO_ID      => "ti-cash-register",
        ROL_COORDINADOR_ID => "ti-user-star",
        _                  => "ti-user"
    };

    private static string ColorRol(int rolId) => rolId switch
    {
        ROL_ADMIN_ID       => "#dc2626",
        ROL_DOCENTE_ID     => "#2563eb",
        ROL_ALUMNO_ID      => "#059669",
        ROL_CAJERO_ID      => "#d97706",
        ROL_COORDINADOR_ID => "#7c3aed",
        _                  => "#6b7280"
    };

    private async Task CargarAlumnosAsync(WizardPaso3ViewModel modelo, string? buscar, bool soloSinVincular)
    {
        var query = _db.Alumnos
            .Include(a => a.Carrera)
            .Include(a => a.Usuarioalumnos)
            .AsNoTracking()
            .Where(a => a.Activo == true)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var t = buscar.Trim().ToLower();
            query = query.Where(a =>
                a.Matricula.ToLower().Contains(t) ||
                a.Nombre.ToLower().Contains(t) ||
                a.Apellidopaterno.ToLower().Contains(t) ||
                (a.Apellidomaterno != null && a.Apellidomaterno.ToLower().Contains(t)));
        }

        if (soloSinVincular)
            query = query.Where(a => !a.Usuarioalumnos.Any());

        var lista = await query.OrderBy(a => a.Apellidopaterno).Take(60).ToListAsync();

        // Traer los nombres de usuario ya vinculados en un solo query
        var alumnoIds = lista.Select(a => a.Id).ToList();
        var vinculadosDic = await _db.Usuarioalumnos
            .Where(ua => alumnoIds.Contains(ua.Alumnoid))
            .Include(ua => ua.Usuario)
            .ToDictionaryAsync(ua => ua.Alumnoid, ua => ua.Usuario.Usuario1);

        modelo.Alumnos = lista.Select(a => new AlumnoCard
        {
            Id               = a.Id,
            Matricula        = a.Matricula,
            NombreCompleto   = $"{a.Nombre} {a.Apellidopaterno} {a.Apellidomaterno}".Replace("  ", " ").Trim(),
            CarreraNombre    = a.Carrera?.Nombre ?? "",
            Correo           = a.Correo,
            YaVinculado      = vinculadosDic.ContainsKey(a.Id),
            UsuarioVinculado = vinculadosDic.GetValueOrDefault(a.Id)
        }).ToList();
    }

    private async Task CargarMaestrosAsync(WizardPaso3ViewModel modelo, string? buscar, bool soloSinVincular)
    {
        var query = _db.Maestros
            .Include(m => m.Usuariomaestros)
            .AsNoTracking()
            .Where(m => m.Activo == true)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var t = buscar.Trim().ToLower();
            query = query.Where(m =>
                m.Numempleado.ToLower().Contains(t) ||
                m.Nombre.ToLower().Contains(t) ||
                m.Apellidopaterno.ToLower().Contains(t) ||
                (m.Apellidomaterno != null && m.Apellidomaterno.ToLower().Contains(t)));
        }

        if (soloSinVincular)
            query = query.Where(m => !m.Usuariomaestros.Any());

        var lista = await query.OrderBy(m => m.Apellidopaterno).Take(60).ToListAsync();

        var maestroIds = lista.Select(m => m.Id).ToList();
        var vinculadosDic = await _db.Usuariomaestros
            .Where(um => maestroIds.Contains(um.Maestroid))
            .Include(um => um.Usuario)
            .ToDictionaryAsync(um => um.Maestroid, um => um.Usuario.Usuario1);

        modelo.Maestros = lista.Select(m => new MaestroCard
        {
            Id               = m.Id,
            NumeroEmpleado   = m.Numempleado,
            NombreCompleto   = $"{m.Nombre} {m.Apellidopaterno} {m.Apellidomaterno}".Replace("  ", " ").Trim(),
            Correo           = m.Correo,
            YaVinculado      = vinculadosDic.ContainsKey(m.Id),
            UsuarioVinculado = vinculadosDic.GetValueOrDefault(m.Id)
        }).ToList();
    }

    private async Task CargarCarrerasAsync(WizardPaso3ViewModel modelo, string? buscar)
    {
        var query = _db.Carreras.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var t = buscar.Trim().ToLower();
            query = query.Where(c =>
                (c.Clave != null && c.Clave.ToLower().Contains(t)) ||
                c.Nombre.ToLower().Contains(t));
        }

        var lista = await query.OrderBy(c => c.Nombre).ToListAsync();

        var carreraIds = lista.Select(c => c.Id).ToList();

        var alumnosPorCarr = await _db.Alumnos
            .Where(a => carreraIds.Contains(a.Carreraid))
            .GroupBy(a => a.Carreraid)
            .Select(g => new { Id = g.Key, T = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.T);

        var coordsPorCarr = await _db.Coordinadorcarreras
            .Where(cc => carreraIds.Contains(cc.Carreraid) && cc.Activo)
            .GroupBy(cc => cc.Carreraid)
            .Select(g => new { Id = g.Key, T = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.T);

        modelo.Carreras = lista.Select(c => new CarreraCard
        {
            Id                            = c.Id,
            Clave                         = c.Clave ?? "",
            Nombre                        = c.Nombre,
            TotalAlumnos                  = alumnosPorCarr.GetValueOrDefault(c.Id, 0),
            TotalCoordinadoresActuales    = coordsPorCarr.GetValueOrDefault(c.Id, 0)
        }).ToList();
    }

    private async Task<string?> ObtenerNombreVinculadoAsync(WizardEstado estado)
    {
        if (estado.AlumnoId.HasValue)
        {
            var a = await _db.Alumnos.FindAsync(estado.AlumnoId.Value);
            return a is null ? null : $"{a.Matricula} · {a.Nombre} {a.Apellidopaterno} {a.Apellidomaterno}".Replace("  ", " ").Trim();
        }
        if (estado.MaestroId.HasValue)
        {
            var m = await _db.Maestros.FindAsync(estado.MaestroId.Value);
            return m is null ? null : $"{m.Numempleado} · {m.Nombre} {m.Apellidopaterno} {m.Apellidomaterno}".Replace("  ", " ").Trim();
        }
        if (estado.CarrerasIds.Count > 0)
        {
            var carreras = await _db.Carreras
                .Where(c => estado.CarrerasIds.Contains(c.Id))
                .Select(c => c.Clave + " · " + c.Nombre)
                .ToListAsync();
            return string.Join("  |  ", carreras);
        }
        return null;
    }
}
