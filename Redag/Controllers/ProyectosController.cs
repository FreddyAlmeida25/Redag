using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers
{
    public class ProyectosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProyectosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = _context.Inicio.FirstOrDefault() ?? new Inicio();
            model.Contactanos = _context.Contactanos.FirstOrDefault() ?? new Contactanos();

            var propiedades = _context.Propiedades.ToList();
            foreach (var propieda in propiedades)
            {
                propieda.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == propieda.IdPropiedad).ToList();
            }
            model.Propiedades = propiedades;
            return View(model);
        }
    }
}
