using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class SobreNosotros
    {
        [Key]
        public int IdSobreNosotros { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
        public string Mision { get; set; } = string.Empty;
        public string Vision { get; set; } = string.Empty;
        public string Imagen1 { get; set; } = string.Empty;
        public string Imagen2 { get; set; } = string.Empty;
        public string Imagen3 { get; set; } = string.Empty;
        public bool Estado { get; set; } = true; // Default for boolean fields
        public DateTime FechaModificacion { get; set; } = DateTime.UtcNow; // Default to current date/time
    }
}
