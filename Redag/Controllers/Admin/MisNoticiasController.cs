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

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var noticia = await _context.Noticias.FirstOrDefaultAsync(n => n.IdNoticia == id);

            if (noticia == null)
            {
                TempData["Warning"] = "La noticia ya no existe o fue eliminada previamente.";
                return RedirectToAction(nameof(Index));
            }

            _context.Noticias.Remove(noticia);
            await _context.SaveChangesAsync();

            TempData["Success"] = "La noticia se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
