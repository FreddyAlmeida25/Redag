using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class MiNoticiaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MiNoticiaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Create or Edit View

        public async Task<IActionResult> Index()
        {
            Noticia noticia;

            // Create a new noticia instance
            noticia = new Noticia
            {
                FechaModificacion = DateTime.UtcNow,
                Estado = true
            };

            return View(noticia);
        }

        // GET: MiNoticia/Edit/{id}
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            // Find the noticia by its ID
            var noticia = await _context.Noticias
                .FirstOrDefaultAsync(p => p.IdNoticia == id);

            if (noticia == null)
            {
                return NotFound(); // Handle if the record does not exist
            }

            // Pass the noticia model to the view
            return View("Index", noticia);
        }

        // POST: Save Noticia (Create or Update)
        [HttpPost("Save")]
        public async Task<IActionResult> Save(Noticia model, IFormFile imagen)
        {
            Noticia item;

            if (model.IdNoticia > 0)
            {
                // Edit existing noticia
                item = await _context.Noticias.FirstOrDefaultAsync(p => p.IdNoticia == model.IdNoticia);

                if (item == null)
                {
                    return NotFound();
                }

                // Update property fields
                item.Titulo = model.Titulo ?? string.Empty;
                item.Detalle = model.Detalle ?? string.Empty;
                item.Autor = model.Autor ?? string.Empty;
                item.Fecha = model.Fecha ?? string.Empty;
                if(model.Imagen == null)
                    item.Imagen = item.Imagen ?? string.Empty;
                else
                    item.Imagen = model.Imagen ?? string.Empty;
                item.Estado = true; //model.Estado;
                item.FechaModificacion = DateTime.UtcNow;

                if (imagen != null && imagen.Length > 0)
                {
                    item.Imagen = await SaveImage(imagen);
                }

                await _context.SaveChangesAsync();
            }
            else
            {
                // Create new noticia
                item = new Noticia
                {
                    Titulo = model.Titulo ?? string.Empty,
                    Detalle = model.Detalle ?? string.Empty,
                    Autor = model.Autor ?? string.Empty,
                    Fecha = model.Fecha ?? string.Empty,
                    Imagen = model.Imagen ?? string.Empty,
                    FechaModificacion = DateTime.UtcNow,
                    Estado = true
                };

                if (imagen != null && imagen.Length > 0)
                {
                    item.Imagen = await SaveImage(imagen);
                }

                _context.Noticias.Add(item);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", "MisNoticias");
        }

        async Task<string> SaveImage(IFormFile imagen)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/noticias");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, imagen.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }

            return $"/uploads/noticias/{imagen.FileName}";
        }

        // POST: Delete Noticia
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Noticias.FirstOrDefaultAsync(p => p.IdNoticia == id);

            if (item == null)
            {
                return NotFound();
            }

            _context.Noticias.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", "MisNoticias");
        }
    }
}
