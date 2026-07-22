using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class GrupoPeriodosController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public GrupoPeriodosController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var registros = _context.Grupoperiodos
                .Include(g => g.Grupo)
                .Include(g => g.Periodo)
                .ToList();

            return View(registros);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Grupos = _context.Grupos
                .Where(g => g.Activo == true)
                .ToList();

            ViewBag.Periodos = _context.Periodosescolares
                .Where(p => p.Activo == true)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Grupoperiodo model)
        {
            ModelState.Remove("Grupo");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Grupoperiodos.Add(model);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Grupos = _context.Grupos.Where(g => g.Activo == true).ToList();
            ViewBag.Periodos = _context.Periodosescolares.Where(p => p.Activo == true).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var registro = _context.Grupoperiodos.Find(id);

            if (registro == null)
                return NotFound();

            ViewBag.Grupos = _context.Grupos.Where(g => g.Activo == true).ToList();
            ViewBag.Periodos = _context.Periodosescolares.Where(p => p.Activo == true).ToList();

            return View(registro);
        }

        [HttpPost]
        public IActionResult Edit(int id, Grupoperiodo model)
        {
            if (id != model.Id)
                return NotFound();

            ModelState.Remove("Grupo");
            ModelState.Remove("Periodo");

            if (ModelState.IsValid)
            {
                _context.Grupoperiodos.Update(model);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Grupos = _context.Grupos.Where(g => g.Activo == true).ToList();
            ViewBag.Periodos = _context.Periodosescolares.Where(p => p.Activo == true).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var registro = _context.Grupoperiodos.Find(id);

            if (registro != null)
            {
                _context.Grupoperiodos.Remove(registro);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}