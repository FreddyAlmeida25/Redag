using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Redag.Models;
using Microsoft.AspNetCore.Authorization;

namespace Redag.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class MiPerfilController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MiPerfilController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var perfil = _context.Contactanos.FirstOrDefault() ?? new Contactanos();
            return View(perfil);
        }

        [HttpPost]
        public async Task<IActionResult> SavePerfil(IFormFile Logo, Contactanos model)
        {
            if (Logo != null && Logo.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, Logo.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Logo.CopyToAsync(stream);
                }

                model.Logo = $"/uploads/{Logo.FileName}";
            }

            var existingRecord = _context.Contactanos.FirstOrDefault();
            if (existingRecord != null)
            {
                // Update existing
                existingRecord.EmailPrincipal = model.EmailPrincipal;
                existingRecord.EmailSecundario = model.EmailSecundario;
                existingRecord.TelefonoPrincipal = model.TelefonoPrincipal;
                existingRecord.TelefonoSecundario = model.TelefonoSecundario;
                existingRecord.Direccion = model.Direccion;
                existingRecord.Ciudad = model.Ciudad;
                existingRecord.Pais = model.Pais;
                existingRecord.HorarioAtencion = model.HorarioAtencion;
                existingRecord.EmailRecepcion = model.EmailRecepcion;
                existingRecord.GoogleMapUrl = model.GoogleMapUrl;
                if (model.Logo != "")
                    existingRecord.Logo = model.Logo ?? existingRecord.Logo;
                existingRecord.URL_Instagram = model.URL_Instagram ?? "";
                existingRecord.URL_X = model.URL_X ?? "";
                existingRecord.URL_Facebook = model.URL_Facebook ?? "";
                existingRecord.URL_LinkedIn = model.URL_LinkedIn ?? "";
                existingRecord.URL_YouTube = model.URL_YouTube ?? "";
                _context.Contactanos.Update(existingRecord);
            }
            else
            {
                existingRecord.Estado = true;
                // Add new
                _context.Contactanos.Add(model);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Los cambios se efectuaron correctamente.";
            return RedirectToAction("Index");
        }
    }
}
