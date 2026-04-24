using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers
{
    public class NoticiaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NoticiaController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("Noticia/{id}")]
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
            return View(model);
        }
    }
}