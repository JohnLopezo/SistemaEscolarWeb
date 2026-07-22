using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class MaestrosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public MaestrosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var maestros = _context.Maestros.ToList();
            return View(maestros);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Maestro maestro)
        {
            if (ModelState.IsValid)
            {
                _context.Maestros.Add(maestro);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(maestro);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var maestro = _context.Maestros.Find(id);

            if (maestro == null)
                return NotFound();

            return View(maestro);
        }

        [HttpPost]
        public IActionResult Edit(int id, Maestro maestro)
        {
            if (id != maestro.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Maestros.Update(maestro);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(maestro);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var maestro = _context.Maestros.Find(id);

            if (maestro == null)
                return NotFound();

            return View(maestro);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var maestro = _context.Maestros.Find(id);

            if (maestro != null)
            {
                _context.Maestros.Remove(maestro);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}