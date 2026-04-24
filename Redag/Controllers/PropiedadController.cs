using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers
{
    public class PropiedadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PropiedadController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("Propiedad/{id}")]
        public IActionResult Index(int id)
        {
            var model = _context.Inicio.FirstOrDefault() ?? new Inicio();
            model.Contactanos = _context.Contactanos.FirstOrDefault() ?? new Contactanos();
            model.Noticia = _context.Noticias.Where(x => x.IdNoticia == id).FirstOrDefault() ?? new Noticia();
            model.Noticias = _context.Noticias
                                        .Where(n => n.IdNoticia != id) // Exclude the current item
                                        .OrderByDescending(n => n.IdNoticia)  // Order by descending to get the most recent items
                                        .Take(3)                       // Take the last 3 items
                                        .ToList() ?? new List<Noticia>();

            var propiedades = _context.Propiedades.ToList();
            foreach (var propieda in propiedades)
            {
                propieda.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == propieda.IdPropiedad).ToList();
            }
            model.Propiedades = propiedades;

            var propiedad = _context.Propiedades.Where(n => n.IdPropiedad == id).FirstOrDefault();
            propiedad.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == id).ToList();
            model.Propiedad = propiedad;

            return View(model);
        }
    }
}