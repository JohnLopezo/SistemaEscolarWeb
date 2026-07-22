using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class AsistenciasController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public AsistenciasController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var asistencias = _context.Asistencias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .ToList();

            return View(asistencias);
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

            return View();
        }

        [HttpPost]
        public IActionResult Create(Asistencia asistencia)
        {
            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");

            if (ModelState.IsValid)
            {
                _context.Asistencias.Add(asistencia);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Materias = _context.Materias.Where(m => m.Activa == true).ToList();

            return View(asistencia);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var asistencia = _context.Asistencias.Find(id);

            if (asistencia == null)
                return NotFound();

            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            return View(asistencia);
        }
        [HttpPost]
        public IActionResult Edit(int id, Asistencia asistencia)
        {
            if (id != asistencia.Id)
                return NotFound();

            ModelState.Remove("Alumno");
            ModelState.Remove("Materia");

            if (ModelState.IsValid)
            {
                _context.Asistencias.Update(asistencia);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Materias = _context.Materias.Where(m => m.Activa == true).ToList();

            return View(asistencia);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var asistencia = _context.Asistencias.Find(id);

            if (asistencia != null)
            {
                _context.Asistencias.Remove(asistencia);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}