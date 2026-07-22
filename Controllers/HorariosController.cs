using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class HorariosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public HorariosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var horarios = _context.Horarios
                .Include(h => h.Materia)
                .Include(h => h.Maestro)
                .Include(h => h.Aula)
                .ToList();

            return View(horarios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Maestros = _context.Maestros
                .Where(m => m.Activo == true)
                .ToList();

            ViewBag.Aulas = _context.Aulas.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Horario horario)
        {
            ModelState.Remove("Materia");
            ModelState.Remove("Maestro");
            ModelState.Remove("Aula");

            if (ModelState.IsValid)
            {
                _context.Horarios.Add(horario);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Materias = _context.Materias.Where(m => m.Activa == true).ToList();
            ViewBag.Maestros = _context.Maestros.Where(m => m.Activo == true).ToList();
            ViewBag.Aulas = _context.Aulas.ToList();

            return View(horario);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var horario = _context.Horarios.Find(id);

            if (horario == null)
                return NotFound();

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Maestros = _context.Maestros
                .Where(m => m.Activo == true)
                .ToList();

            ViewBag.Aulas = _context.Aulas.ToList();

            return View(horario);
        }
        [HttpPost]
        public IActionResult Edit(int id, Horario horario)
        {
            if (id != horario.Id)
                return NotFound();

            ModelState.Remove("Materia");
            ModelState.Remove("Maestro");
            ModelState.Remove("Aula");

            if (ModelState.IsValid)
            {
                _context.Horarios.Update(horario);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Materias = _context.Materias
                .Where(m => m.Activa == true)
                .ToList();

            ViewBag.Maestros = _context.Maestros
                .Where(m => m.Activo == true)
                .ToList();

            ViewBag.Aulas = _context.Aulas.ToList();

            return View(horario);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var horario = _context.Horarios.Find(id);

            if (horario != null)
            {
                _context.Horarios.Remove(horario);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}