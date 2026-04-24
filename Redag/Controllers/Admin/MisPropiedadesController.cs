using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using System.IO;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class MisPropiedadesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MisPropiedadesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Create or Edit View

        public async Task<IActionResult> Index()
        {
            Propiedad propiedad;
            
            // Create a new property instance
            propiedad = new Propiedad
            {
                FechaModificacion = DateTime.UtcNow,
                Estado = true
            };

            return View(propiedad);
        }

        // GET: MisPropiedades/Edit/{id}
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            // Find the property by its ID
            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(p => p.IdPropiedad == id);

            propiedad.Images = await _context.PropiedadesImage.Where(x => x.IdPropiedad == propiedad.IdPropiedad).ToListAsync();

            if (propiedad == null)
            {
                return NotFound(); // Handle if the record does not exist
            }

            // Pass the property model to the view
            return View("Index", propiedad);
        }

        // POST: Save Property (Create or Update)
        [HttpPost("Save")]
        public async Task<IActionResult> Save(Propiedad model, List<IFormFile> imageFiles, int? MainImageId, string DeletedImages)
        {
            Propiedad propiedad;

            if (model.IdPropiedad > 0)
            {
                // Edit existing property
                propiedad = await _context.Propiedades
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.IdPropiedad == model.IdPropiedad);

                if (propiedad == null)
                {
                    return NotFound();
                }

                // Update property fields
                propiedad.Nombre = model.Nombre ?? string.Empty;
                propiedad.Ciudad = model.Ciudad ?? string.Empty;
                propiedad.Precio = model.Precio;
                propiedad.Descripcion = model.Descripcion ?? string.Empty;
                propiedad.Caracteristicas = model.Caracteristicas ?? string.Empty;
                propiedad.NumeroHabitaciones = model.NumeroHabitaciones;
                propiedad.NumeroDormitorios = model.NumeroDormitorios;
                propiedad.NumeroBanos = model.NumeroBanos;
                propiedad.Dimensiones = model.Dimensiones ?? string.Empty;
                propiedad.GoogleMapUrl = model.GoogleMapUrl ?? string.Empty;
                propiedad.Estado = model.Estado;
                propiedad.FechaModificacion = DateTime.UtcNow;

                // Update MainImage
                if (MainImageId.HasValue)
                {
                    // Fetch all images for the property
                    var allImages = await _context.PropiedadesImage
                        .Where(x => x.IdPropiedad == propiedad.IdPropiedad)
                        .ToListAsync();

                    // Update the MainImage flag
                    foreach (var image in allImages)
                    {
                        image.MainImage = (image.Id == MainImageId.Value);
                    }
                }
            }
            else
            {
                // Create new property
                propiedad = new Propiedad
                {
                    Nombre = model.Nombre ?? string.Empty,
                    Ciudad = model.Ciudad ?? string.Empty,
                    Precio = model.Precio,
                    Descripcion = model.Descripcion ?? string.Empty,
                    Caracteristicas = model.Caracteristicas ?? string.Empty,
                    NumeroHabitaciones = model.NumeroHabitaciones,
                    NumeroDormitorios = model.NumeroDormitorios,
                    NumeroBanos = model.NumeroBanos,
                    Dimensiones = model.Dimensiones ?? string.Empty,
                    GoogleMapUrl = model.GoogleMapUrl ?? string.Empty,
                    FechaModificacion = DateTime.UtcNow,
                    Estado = true
                };

                _context.Propiedades.Add(propiedad);
                await _context.SaveChangesAsync();
            }

            // Delete images
            if (!string.IsNullOrEmpty(DeletedImages))
            {
                var imageIdsToDelete = System.Text.Json.JsonSerializer.Deserialize<List<int>>(DeletedImages);
                if (imageIdsToDelete != null)
                {
                    foreach (var imageId in imageIdsToDelete)
                    {
                        var image = await _context.PropiedadesImage.FirstOrDefaultAsync(i => i.Id == imageId);
                        if (image != null)
                        {
                            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(imagePath))
                            {
                                System.IO.File.Delete(imagePath);
                            }

                            _context.PropiedadesImage.Remove(image);
                        }
                    }
                }
            }

            // Handle uploaded images
            if (imageFiles != null && imageFiles.Any())
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/propiedades");
                Directory.CreateDirectory(uploadsFolder);

                foreach (var file in imageFiles)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var newImage = new PropiedadImage
                    {
                        IdPropiedad = propiedad.IdPropiedad,
                        ImagePath = $"/uploads/propiedades/{fileName}",
                        MainImage = false
                    };

                    _context.PropiedadesImage.Add(newImage);
                }
            }            

            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", "MisProyectos");
        }



        // POST: Delete Property
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var propiedad = await _context.Propiedades
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.IdPropiedad == id);

            if (propiedad == null)
            {
                return NotFound();
            }

            // Delete images
            foreach (var image in propiedad.Images)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.PropiedadesImage.Remove(image);
            }

            _context.Propiedades.Remove(propiedad);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", "MisProyectos");
        }
    }
}
