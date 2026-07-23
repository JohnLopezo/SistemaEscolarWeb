using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class AlumnosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public AlumnosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        // ─────────────────────────  LISTADO  ─────────────────────────
        public async Task<IActionResult> Index(string? buscar)
        {
            var query = _context.Alumnos
                                .Include(a => a.Carrera)
                                .AsNoTracking()
                                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                query = query.Where(a =>
                    a.Nombre.Contains(buscar) ||
                    a.Apellidopaterno.Contains(buscar) ||
                    a.Matricula.Contains(buscar));
            }

            ViewBag.Buscar = buscar;
            return View(await query.OrderBy(a => a.Matricula).ToListAsync());
        }

        // ─────────────────────────  CREATE (GET)  ─────────────────────────
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarCarrerasAsync();
            return View();
        }

        // ─────────────────────────  CREATE (POST)  ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alumno alumno)
        {
            ModelState.Remove(nameof(Alumno.Carrera));

            if (ModelState.IsValid)
            {
                // Validar matrícula única
                var existe = await _context.Alumnos
                    .AnyAsync(a => a.Matricula == alumno.Matricula);

                if (existe)
                {
                    ModelState.AddModelError(nameof(Alumno.Matricula),
                        "Ya existe un alumno con esa matrícula.");
                }
                else
                {
                    _context.Alumnos.Add(alumno);
                    await _context.SaveChangesAsync();
                    TempData["Msg"] = "Alumno creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
            }

            await CargarCarrerasAsync(alumno.Carreraid);
            return View(alumno);
        }

        // ─────────────────────────  EDIT (GET)  ─────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null) return NotFound();

            await CargarCarrerasAsync(alumno.Carreraid);
            return View(alumno);
        }

        // ─────────────────────────  EDIT (POST)  ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Alumno alumno)
        {
            if (id != alumno.Id) return NotFound();

            ModelState.Remove(nameof(Alumno.Carrera));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Alumnos.Update(alumno);
                    await _context.SaveChangesAsync();
                    TempData["Msg"] = "Alumno actualizado.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Alumnos.Any(a => a.Id == id)) return NotFound();
                    throw;
                }
            }

            await CargarCarrerasAsync(alumno.Carreraid);
            return View(alumno);
        }

        // ─────────────────────────  DELETE (GET)  ─────────────────────────
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var alumno = await _context.Alumnos
                .Include(a => a.Carrera)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alumno == null) return NotFound();
            return View(alumno);
        }

        // ─────────────────────────  DELETE (POST)  ─────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno != null)
            {
                _context.Alumnos.Remove(alumno);
                await _context.SaveChangesAsync();
                TempData["Msg"] = "Alumno eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────  HELPERS  ─────────────────────────
        private async Task CargarCarrerasAsync(int? seleccionado = null)
        {
            var carreras = await _context.Carreras
                .Where(c => c.Activa == true)
                .OrderBy(c => c.Nombre)
                .AsNoTracking()
                .ToListAsync();

            // SelectList es más idiomático que ViewBag con listas crudas
            ViewBag.Carreras = new SelectList(carreras, "Id", "Nombre", seleccionado);
        }
    }
}
