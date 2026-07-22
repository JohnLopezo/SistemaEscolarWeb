using Microsoft.AspNetCore.Mvc;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Controllers
{
    public class CarrerasController : Controller
    {
        private readonly SistemaEscolarContext _context;

        public CarrerasController(SistemaEscolarContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var carreras = _context.Carreras.ToList();

            return View(carreras);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Carrera carrera)
        {
            if (ModelState.IsValid)
            {
                _context.Carreras.Add(carrera);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(carrera);
        }
        public IActionResult Edit(int id)
        {
            var carrera = _context.Carreras.Find(id);

            if (carrera == null)
                return NotFound();

            return View(carrera);
        }
        [HttpPost]
        public IActionResult Edit(int id, Carrera carrera)
        {
            Console.WriteLine($"Activa: {carrera.Activa}");

            if (id != carrera.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Carreras.Update(carrera);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(carrera);
        }
    }
}