using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class Noticia
    {
        [Key]
        public int IdNoticia { get; set; }
        public string Titulo { get; set; }
        public string Detalle { get; set; }
        public string Imagen { get; set; }
        public string Fecha { get; set; }
        public string Autor { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
