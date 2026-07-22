using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class PagosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public PagosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pagos = _context.Pagos
                .Include(p => p.Alumno)
                .Include(p => p.Conceptopago)
                .ToList();

            return View(pagos);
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
        public IActionResult Create(Pago pago)
        {
            ModelState.Remove("Alumno");
            ModelState.Remove("Conceptopago");

            if (ModelState.IsValid)
            {
                _context.Pagos.Add(pago);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos.Where(a => a.Activo == true).ToList();
            ViewBag.Conceptos = _context.Conceptospagos.Where(c => c.Activo == true).ToList();

            return View(pago);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var pago = _context.Pagos.Find(id);

            if (pago == null)
                return NotFound();

            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Conceptos = _context.Conceptospagos
                .Where(c => c.Activo == true)
                .ToList();

            return View(pago);
        }
        [HttpPost]
        public IActionResult Edit(int id, Pago pago)
        {
            if (id != pago.Id)
                return NotFound();

            ModelState.Remove("Alumno");
            ModelState.Remove("Conceptopago");

            if (ModelState.IsValid)
            {
                _context.Pagos.Update(pago);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alumnos = _context.Alumnos
                .Where(a => a.Activo == true)
                .ToList();

            ViewBag.Conceptos = _context.Conceptospagos
                .Where(c => c.Activo == true)
                .ToList();

            return View(pago);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var pago = _context.Pagos.Find(id);

            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}