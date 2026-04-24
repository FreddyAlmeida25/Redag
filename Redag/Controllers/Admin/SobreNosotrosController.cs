using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.Linq;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class SobreNosotrosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SobreNosotrosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // Load the existing "Sobre Nosotros" data
            var model = _context.SobreNosotros.FirstOrDefault() ?? new SobreNosotros();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveNosotros(IFormFile ImageFile1, IFormFile ImageFile2, IFormFile ImageFile3, SobreNosotros model)
        {
            if (ImageFile1 != null && ImageFile1.Length > 0)
            {
                // Get the file extension
                var imageExtension = Path.GetExtension(ImageFile1.FileName).ToLower();

                // Validate image file type
                var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                if (!allowedImageExtensions.Contains(imageExtension))
                {
                    TempData["Warning"] = "Solo se permiten imagenes";
                    return RedirectToAction("Index", new { activeTab = "nosotros" });
                }

                // Save the image file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var imagePath = Path.Combine(uploadsFolder, ImageFile1.FileName);
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    ImageFile1.CopyTo(fileStream);
                }

                model.Imagen1 = $"/uploads/images/{ImageFile1.FileName}";
            }
            if (ImageFile2 != null && ImageFile2.Length > 0)
            {
                // Get the file extension
                var imageExtension = Path.GetExtension(ImageFile2.FileName).ToLower();

                // Validate image file type
                var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                if (!allowedImageExtensions.Contains(imageExtension))
                {
                    TempData["Warning"] = "Solo se permiten imagenes";
                    return RedirectToAction("Index", new { activeTab = "nosotros" });
                }

                // Save the image file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var imagePath = Path.Combine(uploadsFolder, ImageFile2.FileName);
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    ImageFile2.CopyTo(fileStream);
                }

                model.Imagen2 = $"/uploads/images/{ImageFile2.FileName}";
            }
            if (ImageFile3 != null && ImageFile3.Length > 0)
            {
                // Get the file extension
                var imageExtension = Path.GetExtension(ImageFile3.FileName).ToLower();

                // Validate image file type
                var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                if (!allowedImageExtensions.Contains(imageExtension))
                {
                    TempData["Warning"] = "Solo se permiten imagenes";
                    return RedirectToAction("Index", new { activeTab = "nosotros" });
                }

                // Save the image file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var imagePath = Path.Combine(uploadsFolder, ImageFile3.FileName);
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    ImageFile3.CopyTo(fileStream);
                }

                model.Imagen3 = $"/uploads/images/{ImageFile3.FileName}";
            }
            var existingRecord = _context.SobreNosotros.FirstOrDefault();
            if (existingRecord != null)
            {
                // Update the existing record
                existingRecord.Titulo = model.Titulo;
                existingRecord.Detalle = model.Detalle;
                existingRecord.Mision = model.Mision;
                existingRecord.Vision = model.Vision;
                if (model.Imagen1 != "")
                    existingRecord.Imagen1 = model.Imagen1;
                if (model.Imagen2 != "")
                    existingRecord.Imagen2 = model.Imagen2;
                if (model.Imagen3 != "")
                    existingRecord.Imagen3 = model.Imagen3;
                _context.SobreNosotros.Update(existingRecord);
            }
            else
            {
                // Update the existing record
                model.Titulo = model.Titulo ?? "";
                model.Detalle = model.Detalle ?? "";
                model.Mision = model.Mision ?? "";
                model.Vision = model.Vision ?? "";
                model.Imagen1 = model.Imagen1 ?? "";
                model.Imagen2 = model.Imagen2 ?? "";
                model.Imagen3 = model.Imagen3 ?? "";
                // Create a new record
                _context.SobreNosotros.Add(model);
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index");
        }
    }
}