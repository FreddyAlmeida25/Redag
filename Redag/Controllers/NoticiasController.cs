using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers
{
    public class NoticiasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NoticiasController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = _context.Inicio.FirstOrDefault() ?? new Inicio();
            model.Contactanos = _context.Contactanos.FirstOrDefault() ?? new Contactanos();
            model.Noticias = _context.Noticias.ToList() ?? new List<Noticia>();
            return View(model);
        }
    }
}