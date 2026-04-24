using System.ComponentModel.DataAnnotations;

namespace Redag.Models
{
    public class PropiedadImage
    {
        [Key]
        public int Id { get; set; }
        public int IdPropiedad { get; set; }
        public string ImagePath { get; set; }
        public bool MainImage { get; set; }

        //public virtual Propiedad Propiedad { get; set; }
    }
}
