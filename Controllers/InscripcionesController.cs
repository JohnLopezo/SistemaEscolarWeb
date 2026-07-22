using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public InscripcionesController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var inscripciones = _context.Inscripciones
                .Include(i => i.Alumno)
                .Include(i => i.Materia)
                .Include(i => i.Periodo)
                .ToList();

            return View(inscripciones);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Periodos = _context.Periodosescolares
                .Where(p => p.Activo == true)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Inscripcione inscripcion)
        {
            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Inscripciones.Add(inscripcion);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Materias = _context.Materias.Where(m => m.Activa == true).ToList();
            ViewBag.Periodos = _context.Periodosescolares.Where(p => p.Activo == true).ToList();

            return View(inscripcion);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var inscripcion = _context.Inscripciones.Find(id);

            if (inscripcion == null)
                return NotFound();

            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Periodos = _context.Periodosescolares
                .Where(p => p.Activo == true)
                .ToList();

            return View(inscripcion);
        }

        [HttpPost]
        public IActionResult Edit(int id, Inscripcione model)
        {
            if (id != model.Id)
                return NotFound();

            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Inscripciones.Update(model);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Periodos = _context.Periodosescolares
                .Where(p => p.Activo == true)
                .ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var inscripcion = _context.Inscripciones.Find(id);

            if (inscripcion != null)
            {
                _context.Inscripciones.Remove(inscripcion);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}