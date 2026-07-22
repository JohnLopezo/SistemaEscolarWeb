using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class ConceptosPagoController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public ConceptosPagoController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Conceptospagos.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Conceptospago concepto)
        {
            if (ModelState.IsValid)
            {
                concepto.Fechacreacion = DateTime.Now;

                _context.Conceptospagos.Add(concepto);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(concepto);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var concepto = _context.Conceptospagos.Find(id);

            if (concepto == null)
                return NotFound();

            return View(concepto);
        }

        [HttpPost]
        public IActionResult Edit(int id, Conceptospago concepto)
        {
            if (id != concepto.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Conceptospagos.Update(concepto);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(concepto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var concepto = _context.Conceptospagos.Find(id);

            if (concepto != null)
            {
                _context.Conceptospagos.Remove(concepto);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}