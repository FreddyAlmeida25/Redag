using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Redag.Models;
using Microsoft.AspNetCore.Authorization;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")] // o solo [Authorize] si no usas roles
    [Route("admin/[controller]")]
    public class MiHomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MiHomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // Fetch the first record or create a new one
            var inicio = _context.Inicio.FirstOrDefault() ?? new Inicio();

            var propiedades = _context.Propiedades.ToList();
            foreach (var propieda in propiedades)
            {
                propieda.Images = _context.PropiedadesImage.Where(x => x.IdPropiedad == propieda.IdPropiedad).ToList();
            }
            inicio.Propiedades = propiedades;

            return View(inicio);
        }

        [HttpPost("SaveBanner")]
        public async Task<IActionResult> SaveBanner([FromForm] Inicio model, IFormFile BannerFile)
        {
            // Fetch the existing record
            var inicio = _context.Inicio.FirstOrDefault();

            if (inicio == null)
            {
                // Create a new record if it doesn't exist
                inicio = new Inicio();
                _context.Inicio.Add(inicio);
            }

            // Update fields, setting default empty string if they are null
            inicio.Slogan = model.Slogan ?? "";
            inicio.SubSlogan = model.SubSlogan ?? "";

            // Handle file upload
            if (BannerFile != null && BannerFile.Length > 0)
            {
                // Save file to wwwroot/video directory
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video", BannerFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await BannerFile.CopyToAsync(stream);
                }

                // Update the Banner field with the uploaded file's path
                inicio.Banner = $"/video/{BannerFile.FileName}";
            }
            else
            {
                // If no file is uploaded, set to an empty string if null
                inicio.Banner = inicio.Banner ?? "";
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index");
        }
        [HttpPost("SaveCaracteristicas")]
        public async Task<IActionResult> SaveCaracteristicas(Inicio model)
        {
            // Fetch the existing record from the database
            var inicio = _context.Inicio.FirstOrDefault();

            if (inicio == null)
            {
                // If no record exists, create a new one
                inicio = new Inicio();
                _context.Inicio.Add(inicio);
            }

            // Ensure no null values are assigned to the model's string fields
            inicio.Caracteristica_Titulo1 = model.Caracteristica_Titulo1 ?? "";
            inicio.Caracteristica_Icono1 = model.Caracteristica_Icono1 ?? "";
            inicio.Caracteristica_Detalle1 = model.Caracteristica_Detalle1 ?? "";

            inicio.Caracteristica_Titulo2 = model.Caracteristica_Titulo2 ?? "";
            inicio.Caracteristica_Icono2 = model.Caracteristica_Icono2 ?? "";
            inicio.Caracteristica_Detalle2 = model.Caracteristica_Detalle2 ?? "";

            inicio.Caracteristica_Titulo3 = model.Caracteristica_Titulo3 ?? "";
            inicio.Caracteristica_Icono3 = model.Caracteristica_Icono3 ?? "";
            inicio.Caracteristica_Detalle3 = model.Caracteristica_Detalle3 ?? "";

            inicio.Caracteristica_Titulo4 = model.Caracteristica_Titulo4 ?? "";
            inicio.Caracteristica_Icono4 = model.Caracteristica_Icono4 ?? "";
            inicio.Caracteristica_Detalle4 = model.Caracteristica_Detalle4 ?? "";

            inicio.Caracteristica_Titulo5 = model.Caracteristica_Titulo5 ?? "";
            inicio.Caracteristica_Icono5 = model.Caracteristica_Icono5 ?? "";
            inicio.Caracteristica_Detalle5 = model.Caracteristica_Detalle5 ?? "";

            inicio.Caracteristica_Titulo6 = model.Caracteristica_Titulo6 ?? "";
            inicio.Caracteristica_Icono6 = model.Caracteristica_Icono6 ?? "";
            inicio.Caracteristica_Detalle6 = model.Caracteristica_Detalle6 ?? "";

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "caracteristicas" });
        }
        [HttpPost("SaveNosotros")]
        public async Task<IActionResult> SaveNosotros(IFormFile ImageFile, IFormFile VideoFile, [FromForm] Inicio model)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Get the file extension
                var imageExtension = Path.GetExtension(ImageFile.FileName).ToLower();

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

                var imagePath = Path.Combine(uploadsFolder, ImageFile.FileName);
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }

                model.ImagenSobreNosotros = $"/uploads/images/{ImageFile.FileName}";
            }

            if (VideoFile != null && VideoFile.Length > 0)
            {
                // Get the file extension
                var videoExtension = Path.GetExtension(VideoFile.FileName).ToLower();

                // Validate video file type
                var allowedVideoExtensions = new[] { ".mp4", ".webm", ".ogg" };
                if (!allowedVideoExtensions.Contains(videoExtension))
                {
                    TempData["Warning"] = "Solo se permiten videos";
                    return RedirectToAction("Index", new { activeTab = "nosotros" });
                }

                // Save the video file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/videos");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var videoPath = Path.Combine(uploadsFolder, VideoFile.FileName);
                using (var fileStream = new FileStream(videoPath, FileMode.Create))
                {
                    VideoFile.CopyTo(fileStream);
                }

                model.VideoSobreNosotros = $"/uploads/videos/{VideoFile.FileName}";
            }


            // Fetch the existing record from the database
            var inicio = _context.Inicio.FirstOrDefault();

            if (inicio == null)
            {
                // If no record exists, create a new one
                inicio = new Inicio();
                _context.Inicio.Add(inicio);
            }

            inicio.TituloSobreNosotros = model.TituloSobreNosotros ?? "";
            inicio.DetalleSobreNosotros = model.DetalleSobreNosotros ?? "";
            if (model.ImagenSobreNosotros != "")
                inicio.ImagenSobreNosotros = model.ImagenSobreNosotros ?? "";
            if (model.VideoSobreNosotros != "")
                inicio.VideoSobreNosotros = model.VideoSobreNosotros ?? "";

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "nosotros" });
        }
        [HttpPost("SavePorque")]
        public async Task<IActionResult> SavePorque(IFormFile ImageFile, IFormFile VideoFile, [FromForm] Inicio model)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Get the file extension
                var imageExtension = Path.GetExtension(ImageFile.FileName).ToLower();

                // Validate image file type
                var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                if (!allowedImageExtensions.Contains(imageExtension))
                {
                    TempData["Warning"] = "Solo se permiten imagenes";
                    return RedirectToAction("Index", new { activeTab = "porque" });
                }

                // Save the image file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var imagePath = Path.Combine(uploadsFolder, ImageFile.FileName);
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }

                model.ImagenPorque = $"/uploads/images/{ImageFile.FileName}";
            }

            // Fetch the existing record from the database
            var inicio = _context.Inicio.FirstOrDefault();

            if (inicio == null)
            {
                // If no record exists, create a new one
                inicio = new Inicio();
                _context.Inicio.Add(inicio);
            }

            inicio.TituloPorqueElegirnos = model.TituloPorqueElegirnos ?? "";
            inicio.DetallePorqueElegirnos = model.DetallePorqueElegirnos ?? "";
            if (model.ImagenPorque != "")
                inicio.ImagenPorque = model.ImagenPorque ?? "";

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "porque" });
        }
        [HttpPost("SaveDestacado")]
        public async Task<IActionResult> SaveDestacado(List<int> ids)
        {
            // Set Home_Destacado to false for all records
            var allPropiedades = _context.Propiedades.ToList();
            foreach (var propiedad in allPropiedades)
            {
                propiedad.Home_Destacado = false;
            }

            // Set Home_Destacado to true for selected IDs
            if (ids != null && ids.Count > 0)
            {
                foreach (var id in ids)
                {
                    var propiedad = allPropiedades.FirstOrDefault(p => p.IdPropiedad == id);
                    if (propiedad != null)
                    {
                        propiedad.Home_Destacado = true;
                    }
                }
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "destacados" });
        }
        [HttpPost("SavePropiedad")]
        public async Task<IActionResult> SavePropiedad(List<int> ids)
        {
            // Set Home_Propiedad to false for all records
            var allPropiedades = _context.Propiedades.ToList();
            foreach (var propiedad in allPropiedades)
            {
                propiedad.Home_Propiedad = false;
            }

            // Set Home_Propiedad to true for selected IDs
            if (ids != null && ids.Count > 0)
            {
                foreach (var id in ids)
                {
                    var propiedad = allPropiedades.FirstOrDefault(p => p.IdPropiedad == id);
                    if (propiedad != null)
                    {
                        propiedad.Home_Propiedad = true;
                    }
                }
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "propiedades" });
        }

        [HttpPost("ToggleDestacado")]
        public async Task<IActionResult> ToggleDestacado(int id)
        {
            // Get the selected property
            var propiedad = _context.Propiedades.FirstOrDefault(p => p.IdPropiedad == id);

            if (propiedad != null)
            {
                if (!propiedad.Home_Destacado)
                {
                    // Check if there are already 3 properties with Home_Destacado = true
                    int activeCount = _context.Propiedades.Count(p => p.Home_Destacado);
                    if (activeCount >= 3)
                    {
                        TempData["Warning"] = "No se pueden activar mas de 3 propiedades destacadas.";
                        return RedirectToAction("Index", new { activeTab = "destacados" });
                    }

                    // Activate the property
                    propiedad.Home_Destacado = true;
                }
                else
                {
                    // Deactivate the property
                    propiedad.Home_Destacado = false;
                }

                // Update the property
                _context.Propiedades.Update(propiedad);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "destacados" });
        }
        [HttpPost("UnselectAllDestacado")]
        public async Task<IActionResult> UnselectAllDestacado()
        {
            // Set Home_Destacado to false for all properties
            var allPropiedades = _context.Propiedades.Where(p => p.Home_Destacado).ToList();
            foreach (var propiedad in allPropiedades)
            {
                propiedad.Home_Destacado = false;
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Todas las propiedades destacadas han sido desactivadas.";
            return RedirectToAction("Index", new { activeTab = "destacados" });
        }

        [HttpPost("TogglePropiedad")]
        public async Task<IActionResult> TogglePropiedad(int id)
        {
            // Get the selected property
            var propiedad = _context.Propiedades.FirstOrDefault(p => p.IdPropiedad == id);

            if (propiedad != null)
            {
                if (!propiedad.Home_Propiedad)
                {
                    // Check if there are already 3 properties with Home_Propiedad = true
                    int activeCount = _context.Propiedades.Count(p => p.Home_Propiedad);
                    if (activeCount >= 3)
                    {
                        TempData["Warning"] = "No se pueden activar mas de 3 propiedades principales.";
                        return RedirectToAction("Index", new { activeTab = "propiedades" });
                    }

                    // Activate the property
                    propiedad.Home_Propiedad = true;
                }
                else
                {
                    // Deactivate the property
                    propiedad.Home_Propiedad = false;
                }

                // Update the property
                _context.Propiedades.Update(propiedad);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index", new { activeTab = "propiedades" });
        }
        [HttpPost("UnselectAllPropiedad")]
        public async Task<IActionResult> UnselectAllPropiedad()
        {
            // Set Home_Destacado to false for all properties
            var allPropiedades = _context.Propiedades.Where(p => p.Home_Propiedad).ToList();
            foreach (var propiedad in allPropiedades)
            {
                propiedad.Home_Propiedad = false;
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            TempData["Success"] = "Todas las propiedades principales han sido desactivadas.";
            return RedirectToAction("Index", new { activeTab = "propiedades" });
        }

    }
}
