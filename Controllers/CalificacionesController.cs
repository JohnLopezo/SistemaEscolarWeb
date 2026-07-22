using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class CalificacionesController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public CalificacionesController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var calificaciones = _context.Calificaciones
                .Include(c => c.Alumno)
                .Include(c => c.Materia)
                .Include(c => c.Maestro)
                .Include(c => c.Periodo)
                .ToList();

            return View(calificaciones);
        }

        [HttpGet]
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Calificacione model)
        {
            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");
            ModelState.Remove("Maestro");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Calificaciones.Add(model);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            CargarCombos();
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var registro = _context.Calificaciones.Find(id);

            if (registro == null)
                return NotFound();

            CargarCombos();
            return View(registro);
        }

        [HttpPost]
        public IActionResult Edit(int id, Calificacione model)
        {
            if (id != model.Id)
                return NotFound();

            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");
            ModelState.Remove("Maestro");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Calificaciones.Update(model);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            CargarCombos();

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var registro = _context.Calificaciones.Find(id);

            if (registro != null)
            {
                _context.Calificaciones.Remove(registro);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        private void CargarCombos()
        {
            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Maestros = _context.Maestros
                .Where(m => m.Activo == true)
                .ToList();

            ViewBag.Periodos = _context.Periodosescolares
                .Where(p => p.Activo == true)
                .ToList();
        }
    }
}