using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class MisNoticiasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MisNoticiasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var noticias = await _context.Noticias.ToListAsync();
            return View(noticias);
        }
    }
}
