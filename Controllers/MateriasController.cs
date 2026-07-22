using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;


namespace SistemaEscolarWeb.Controllers
{
    public class MateriasController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public MateriasController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var materias = _context.Materias.Include(m => m.Carrera).ToList();
            return View(materias);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Carreras = _context.Carreras.Where(c => c.Activa == true).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Materia materia)
        {
            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Materias.Add(materia);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            foreach (var error in ModelState)
            {
                foreach (var e in error.Value.Errors)
                {
                    Console.WriteLine($"{error.Key}: {e.ErrorMessage}");
                }
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(materia);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var materia = _context.Materias.Find(id);

            if (materia == null)
                return NotFound();

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(materia);
        }

        [HttpPost]
        public IActionResult Edit(int id, Materia materia)
        {
            if (id != materia.Id)
                return NotFound();

            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Materias.Update(materia);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(materia);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var materia = _context.Materias
                                  .Include(m => m.Carrera)
                                  .FirstOrDefault(m => m.Id == id);

            if (materia == null)
                return NotFound();

            return View(materia);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var materia = _context.Materias.Find(id);

            if (materia != null)
            {
                _context.Materias.Remove(materia);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}