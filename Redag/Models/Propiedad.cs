using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class Propiedad
    {
        [Key]
        public int IdPropiedad { get; set; }

        public int IdProyecto { get; set; } = 0;

        public string Nombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Debe ser un número válido.")]
        public int NumeroHabitaciones { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "Debe ser un número válido.")]
        public int NumeroDormitorios { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "Debe ser un número válido.")]
        public int NumeroBanos { get; set; } = 0;

        public string Dimensiones { get; set; } = string.Empty;

        [Range(0.0, double.MaxValue, ErrorMessage = "Debe ser un precio válido.")]
        public decimal Precio { get; set; } = 0;

        public string Caracteristicas { get; set; } = string.Empty;
        public string GoogleMapUrl { get; set; } = string.Empty;

        public bool Destacada { get; set; } = false;
        public bool MostrarInicio { get; set; } = false;
        public bool Home_Destacado { get; set; } = false;
        public bool Home_Propiedad { get; set; } = false;
        public bool Estado { get; set; } = false;

        public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;

        //// Navigation property
        //public Proyecto Proyecto { get; set; }

        public virtual List<PropiedadImage> Images { get; set; }
    }
}
