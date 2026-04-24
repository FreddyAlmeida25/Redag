using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers
{
    public class NosotrosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NosotrosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = _context.Inicio.FirstOrDefault() ?? new Inicio();
            model.Contactanos = _context.Contactanos.FirstOrDefault() ?? new Contactanos();
            model.Nosotros = _context.SobreNosotros.FirstOrDefault() ?? new SobreNosotros();
            return View(model);
        }
    }
}