using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class AulasController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public AulasController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var aulas = _context.Aulas.ToList();
            return View(aulas);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Aula aula)
        {
            ModelState.Remove("Horarios");

            if (ModelState.IsValid)
            {
                _context.Aulas.Add(aula);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(aula);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var aula = _context.Aulas.Find(id);

            if (aula == null)
                return NotFound();

            return View(aula);
        }

        [HttpPost]
        public IActionResult Edit(int id, Aula aula)
        {
            if (id != aula.Id)
                return NotFound();

            ModelState.Remove("Horarios");

            if (ModelState.IsValid)
            {
                _context.Aulas.Update(aula);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(aula);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var aula = _context.Aulas.Find(id);

            if (aula != null)
            {
                _context.Aulas.Remove(aula);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}