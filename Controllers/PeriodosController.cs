using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class PeriodosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public PeriodosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var periodos = _context.Periodosescolares.ToList();
            return View(periodos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Periodosescolare periodo)
        {
            if (ModelState.IsValid)
            {
                _context.Periodosescolares.Add(periodo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(periodo);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var periodo = _context.Periodosescolares.Find(id);

            if (periodo == null)
                return NotFound();

            return View(periodo);
        }

        [HttpPost]
        public IActionResult Edit(int id, Periodosescolare periodo)
        {
            if (id != periodo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Periodosescolares.Update(periodo);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(periodo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var periodo = _context.Periodosescolares.Find(id);

            if (periodo == null)
                return NotFound();

            return View(periodo);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var periodo = _context.Periodosescolares.Find(id);

            if (periodo != null)
            {
                _context.Periodosescolares.Remove(periodo);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }


    }
}