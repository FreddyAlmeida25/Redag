using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class Proyecto
    {
        [Key]
        public int IdProyecto { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
