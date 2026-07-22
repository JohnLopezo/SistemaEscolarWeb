using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class AdeudosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public AdeudosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var adeudos = _context.Adeudos
                .Include(a => a.Alumno)
                .Include(a => a.Conceptopago)
                .ToList();

            return View(adeudos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Conceptos = _context.Conceptospagos
                .Where(c => c.Activo == true)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Adeudo adeudo)
        {
            ModelState.Remove("Alumno");
            ModelState.Remove("Conceptopago");

            if (ModelState.IsValid)
            {
                adeudo.Fechageneracion = DateTime.Now;

                _context.Adeudos.Add(adeudo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Conceptos = _context.Conceptospagos.Where(c => c.Activo == true).ToList();

            return View(adeudo);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var adeudo = _context.Adeudos.Find(id);

            if (adeudo == null)
                return NotFound();

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Conceptos = _context.Conceptospagos.Where(c => c.Activo == true).ToList();

            return View(adeudo);
        }

        [HttpPost]
        public IActionResult Edit(int id, Adeudo adeudo)
        {
            if (id != adeudo.Id)
                return NotFound();

            ModelState.Remove("Alumno");
            ModelState.Remove("Conceptopago");

            if (ModelState.IsValid)
            {
                _context.Adeudos.Update(adeudo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Conceptos = _context.Conceptospagos.Where(c => c.Activo == true).ToList();

            return View(adeudo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var adeudo = _context.Adeudos.Find(id);

            if (adeudo != null)
            {
                _context.Adeudos.Remove(adeudo);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        
    }
}