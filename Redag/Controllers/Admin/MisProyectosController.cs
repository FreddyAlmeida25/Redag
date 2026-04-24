using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class MisProyectosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MisProyectosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var propiedades = await _context.Propiedades.ToListAsync();
            foreach(var propieda in propiedades)
            {
                propieda.Images = await _context.PropiedadesImage.Where(x=> x.IdPropiedad == propieda.IdPropiedad).ToListAsync();
            }
            return View(propiedades);
        }
    }
}
