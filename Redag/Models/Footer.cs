using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class Footer
    {
        [Key]
        public int IdFooter { get; set; }
        public string UltimoSlogan { get; set; }
        public string DetalleSlogan { get; set; }
        public string MensajeSuscripcion { get; set; }
        public string NumeroTelefonico { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public string TextoAdicional { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
