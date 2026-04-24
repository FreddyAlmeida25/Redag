using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Diagnostics;

namespace Redag.Controllers
{
    public class HomeController : Controller
    {
        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Fetch the first record or create a new one
            var inicio = _context.Inicio.FirstOrDefault() ?? new Inicio();

            var destacados = _context.Propiedades.Where(x => x.Home_Destacado == true).ToList();
            foreach (var propieda in destacados)
            {
                propieda.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == propieda.IdPropiedad).ToList();
            }
            inicio.Destacados = destacados;

            var propiedades = _context.Propiedades.Where(x => x.Home_Propiedad == true).ToList();
            foreach (var propieda in propiedades)
            {
                propieda.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == propieda.IdPropiedad).ToList();
            }
            inicio.Propiedades = propiedades;

            var noticia = _context.Noticias?
                                    .OrderByDescending(x => x.IdNoticia)
                                    .Take(2)
                                    .ToList() ?? new List<Noticia>();
            inicio.Noticias = noticia;

            inicio.Contactanos = _context.Contactanos.FirstOrDefault() ?? new Contactanos();

            TempData["Slogan"] = inicio.Slogan;
            TempData["SubSlogan"] = inicio.SubSlogan;
            TempData["Video"] = inicio.Banner;

            return View(inicio);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
