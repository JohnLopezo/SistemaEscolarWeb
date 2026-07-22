using Microsoft.AspNetCore.Mvc;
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

        // LISTADO
        public IActionResult Index()
        {
            var alumnos = _context.Alumnos
                                  .Include(a => a.Carrera)
                                  .ToList();

            return View(alumnos);
        }

        // CREAR
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Alumno alumno)
        {
            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Alumnos.Add(alumno);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(alumno);
        }

        // EDITAR
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var alumno = _context.Alumnos.Find(id);

            if (alumno == null)
                return NotFound();

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(alumno);
        }

        [HttpPost]
        public IActionResult Edit(int id, Alumno alumno)
        {
            if (id != alumno.Id)
                return NotFound();

            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Alumnos.Update(alumno);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(alumno);
        }

        // ELIMINAR
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var alumno = _context.Alumnos
                                 .Include(a => a.Carrera)
                                 .FirstOrDefault(a => a.Id == id);

            if (alumno == null)
                return NotFound();

            return View(alumno);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var alumno = _context.Alumnos.Find(id);

            if (alumno != null)
            {
                _context.Alumnos.Remove(alumno);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}