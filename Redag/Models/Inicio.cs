using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Redag.Models
{
    public class Inicio
    {
        [Key]
        public int IdInicio { get; set; }
        public string Slogan { get; set; } = string.Empty;
        public string SubSlogan { get; set; } = string.Empty;
        public string Banner { get; set; } = string.Empty;
        public string TituloSobreNosotros { get; set; } = string.Empty;
        public string DetalleSobreNosotros { get; set; } = string.Empty;
        public string ImagenSobreNosotros { get; set; } = string.Empty;
        public string VideoSobreNosotros { get; set; } = string.Empty;
        public string TituloDestacado { get; set; } = string.Empty;
        public string TituloUltimasPropiedades { get; set; } = string.Empty;
        public string TituloPorqueElegirnos { get; set; } = string.Empty;
        public string DetallePorqueElegirnos { get; set; } = string.Empty;
        public string ImagenPorque { get; set; } = string.Empty;
        public string TituloCaracteristicas { get; set; } = string.Empty;
        public string Caracteristica_Icono1 { get; set; } = string.Empty;
        public string Caracteristica_Titulo1 { get; set; } = string.Empty;
        public string Caracteristica_Detalle1 { get; set; } = string.Empty;
        public string Caracteristica_Icono2 { get; set; } = string.Empty;
        public string Caracteristica_Titulo2 { get; set; } = string.Empty;
        public string Caracteristica_Detalle2 { get; set; } = string.Empty;
        public string Caracteristica_Icono3 { get; set; } = string.Empty;
        public string Caracteristica_Titulo3 { get; set; } = string.Empty;
        public string Caracteristica_Detalle3 { get; set; } = string.Empty;
        public string Caracteristica_Icono4 { get; set; } = string.Empty;
        public string Caracteristica_Titulo4 { get; set; } = string.Empty;
        public string Caracteristica_Detalle4 { get; set; } = string.Empty;
        public string Caracteristica_Icono5 { get; set; } = string.Empty;
        public string Caracteristica_Titulo5 { get; set; } = string.Empty;
        public string Caracteristica_Detalle5 { get; set; } = string.Empty;
        public string Caracteristica_Icono6 { get; set; } = string.Empty;
        public string Caracteristica_Titulo6 { get; set; } = string.Empty;
        public string Caracteristica_Detalle6 { get; set; } = string.Empty;
        public string TituloNoticias { get; set; } = string.Empty;
        public string TituloFooter { get; set; } = string.Empty;
        public string SubTituloFooter { get; set; } = string.Empty;
        public string BannerNosotros { get; set; } = string.Empty;
        public string BannerNoticias { get; set; } = string.Empty;
        public string BannerProyectos { get; set; } = string.Empty;
        public string BannerContactanos { get; set; } = string.Empty;
        public bool Estado { get; set; } = true; // Default for boolean fields
        public DateTime FechaModificacion { get; set; } = DateTime.UtcNow; // Default to current date/time


        // Propiedad no mapeada a la base de datos
        [NotMapped]
        public List<Propiedad> Destacados { get; set; } = new List<Propiedad>();
        [NotMapped]
        public List<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
        [NotMapped]
        public Propiedad Propiedad { get; set; } = new Propiedad();
        [NotMapped]
        public List<Noticia> Noticias { get; set; } = new List<Noticia>();
        [NotMapped]
        public Noticia Noticia { get; set; } = new Noticia();
        [NotMapped]
        public Contactanos Contactanos { get; set; } = new Contactanos();
        [NotMapped]
        public SobreNosotros Nosotros { get; set; } = new SobreNosotros();
    }
}
