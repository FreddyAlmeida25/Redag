using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class MensajeContactanos
    {
        [Key]
        public int IdMensaje { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Mensaje { get; set; }
        public DateTime FechaEnvio { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
