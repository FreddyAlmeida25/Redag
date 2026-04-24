using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class CaracteristicaInicio
    {
        [Key]
        public int IdCaracteristica { get; set; }
        public string TituloSector { get; set; }
        public string Titulo { get; set; }
        public string Detalle { get; set; }
        public string ClaseIcono { get; set; }
        public int Orden { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
