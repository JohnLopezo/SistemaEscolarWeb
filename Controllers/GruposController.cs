using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class GruposController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public GruposController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var grupos = _context.Grupos
                                 .Include(g => g.Carrera)
                                 .ToList();

            return View(grupos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Grupo grupo)
        {
            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Grupos.Add(grupo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(grupo);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var grupo = _context.Grupos.Find(id);

            if (grupo == null)
                return NotFound();

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(grupo);
        }

        [HttpPost]
        public IActionResult Edit(int id, Grupo grupo)
        {
            if (id != grupo.Id)
                return NotFound();

            ModelState.Remove("Carrera");

            if (ModelState.IsValid)
            {
                _context.Grupos.Update(grupo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = _context.Carreras
                                       .Where(c => c.Activa == true)
                                       .ToList();

            return View(grupo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var grupo = _context.Grupos
                                .Include(g => g.Carrera)
                                .FirstOrDefault(g => g.Id == id);

            if (grupo == null)
                return NotFound();

            return View(grupo);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var grupo = _context.Grupos.Find(id);

            if (grupo != null)
            {
                _context.Grupos.Remove(grupo);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}