using System;
using System.Linq;
using Redag.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Redag
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            //if (!context.Contactanos.Any())
            //{
            //    context.Contactanos.AddRange(
            //        new Contactanos {
            //            EmailPrincipal = "redag.ec@hotmail.com",
            //            EmailSecundario = "redag.ec@hotmail.com",
            //            TelefonoPrincipal = "+593 4 6033200",
            //            TelefonoSecundario = "+593 4 6033200",
            //            Direccion = "Av. de las Americas y Calle pública, Edificio Sky Building, 6to. Piso, oficina 622",
            //            Ciudad = "Guayaquil",
            //            Pais = "Ecuador",
            //            HorarioAtencion = "Lun a Vie: 8:00 - 17:00",
            //            EmailRecepcion = "redag.ec@hotmail.com",
            //            GoogleMapUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d997.1234567890123!2d-79.885614!3d-2.186057!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x902d6d760e6e749f%3A0xa3f1e2f78bc9c5ad!2sThe%20Point%2C%20Guayaquil%2C%20Ecuador!5e0!3m2!1ses!2sec!4v1713786758295",
            //            Logo = "/img/_default/contactanos/logo2.png",
            //            URL_Instagram = "",
            //            URL_Facebook = "",
            //            URL_X = "",
            //            URL_LinkedIn = "",
            //            URL_YouTube = "",
            //            Estado = true, 
            //            FechaModificacion = DateTime.Now 
            //        }
            //    );
            //}
            //if (!context.SobreNosotros.Any())
            //{
            //    context.SobreNosotros.AddRange(
            //        new SobreNosotros
            //        {
            //            Titulo = "La mejor selección de propiedades",
            //            Detalle = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et \r\ndolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip \r\nex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore \r\neu fugiat nulla pariatur.",
            //            Mision = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et \r\ndolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip \r\nex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore \r\neu fugiat nulla pariatur.",
            //            Vision = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et \r\ndolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip \r\nex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore \r\neu fugiat nulla pariatur.",
            //            Imagen1 = "/img/_default/sobrenosotros/about-thumb-01.png",
            //            Imagen2 = "/img/_default/sobrenosotros/about-thumb-02.png",
            //            Imagen3 = "/img/_default/sobrenosotros/about-thumb-03.png",
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        }
            //    );
            //}
            //if (!context.Propiedades.Any())
            //{
            //    context.Propiedades.AddRange(
            //        new Propiedad
            //        {
            //            Nombre = "TORRE VIGÍA DEL MAR",
            //            Ciudad = "Guayaquil",
            //            Pais = "Ecuador",
            //            Descripcion = "<p>Ubicada en el Km. 10,5 en la Ruta del Spondylus dentro de la Urbanización Punta Centinela. TORRE VIGÍA DEL MAR es una edificación con vista al mar privilegiada que se caracteriza por su elegancia, tecnología y sostenibilidad.</p>",
            //            NumeroHabitaciones = 1,
            //            NumeroDormitorios = 1,
            //            NumeroBanos = 1,
            //            Dimensiones = "340",
            //            Precio = 10000,
            //            Caracteristicas = "Elevadores de última generación con tarjeta magnética\r\nPiscina para adultos\r\nPiscina para niños\r\nJacuzzi\r\nCancha de tenis\r\nCancha de básquet\r\nSala de juegos\r\nZona  BBQ\r\nArea de eventos con vista al mar\r\nAcceso privado a la playa\r\nSeguridad 24/7\r\nParqueo",
            //            GoogleMapUrl = "",
            //            Destacada = false,
            //            MostrarInicio = false,
            //            Home_Destacado = true,
            //            Home_Propiedad = true,
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        },
            //        new Propiedad
            //        {
            //            Nombre = "TORRE 1000",
            //            Ciudad = "Guayaquil",
            //            Pais = "Ecuador",
            //            Descripcion = "<p>Ubicada en el Km. 10,5 en la Ruta del Spondylus dentro de la Urbanización Punta Centinela. TORRE 1000 es una edificación con 17 pisos,  102 departamentos con excelente vista al mar.</p>",
            //            NumeroHabitaciones = 1,
            //            NumeroDormitorios = 1,
            //            NumeroBanos = 1,
            //            Dimensiones = "340",
            //            Precio = 10000,
            //            Caracteristicas = "Estructura sismo resistente\r\nPiscina para adultos\r\nPiscina para niños\r\nJacuzzi\r\nCancha de tenis\r\nGimnasio\r\nZona  BBQ\r\nAcceso privado a la playa\r\nSeguridad 24/7\r\nParqueo",
            //            GoogleMapUrl = "",
            //            Destacada = false,
            //            MostrarInicio = false,
            //            Home_Destacado = true,
            //            Home_Propiedad = true,
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        },
            //        new Propiedad
            //        {
            //            Nombre = "TORRE 2000",
            //            Ciudad = "Guayaquil",
            //            Pais = "Ecuador",
            //            Descripcion = "<p>Ubicada en el Km. 10,5 en la Ruta del Spondylus dentro de la Urbanización Punta Centinela. TORRE 2000 es una edificación con 18 pisos, 68 departamentos con excelente vista al mar, destacando por su construcción moderna brindando seguridad, confort y exclusividad.</p>",
            //            NumeroHabitaciones = 1,
            //            NumeroDormitorios = 1,
            //            NumeroBanos = 1,
            //            Dimensiones = "340",
            //            Precio = 10000,
            //            Caracteristicas = "Piscina para niños\r\nJacuzzi\r\nCancha de tenis\r\nSala de Juegos\r\nGimnasio\r\nZona  BBQ\r\nAcceso privado a la playa\r\nSeguridad 24/7\r\nParqueo",
            //            GoogleMapUrl = "",
            //            Destacada = false,
            //            MostrarInicio = false,
            //            Home_Destacado = true,
            //            Home_Propiedad = true,
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        }
            //    );
            //}
            //if (!context.PropiedadesImage.Any())
            //{
            //    for (int x = 1; x <= 8; x++)
            //    {
            //        PropiedadImage imgtemp = new PropiedadImage();
            //        imgtemp.IdPropiedad = 1;
            //        imgtemp.ImagePath = "/img/_default/propiedadimage/1/img (" + x + ").jpg";
            //        imgtemp.MainImage = false;
            //        context.PropiedadesImage.Add(imgtemp);
            //    }
            //    for (int x = 1; x <= 7; x++)
            //    {
            //        PropiedadImage imgtemp = new PropiedadImage();
            //        imgtemp.IdPropiedad = 2;
            //        imgtemp.ImagePath = "/img/_default/propiedadimage/2/img (" + x + ").jpg";
            //        imgtemp.MainImage = false;
            //        context.PropiedadesImage.Add(imgtemp);
            //    }
            //    for (int x = 1; x <= 5; x++)
            //    {
            //        PropiedadImage imgtemp = new PropiedadImage();
            //        imgtemp.IdPropiedad = 3;
            //        imgtemp.ImagePath = "/img/_default/propiedadimage/3/img (" + x + ").jpg";
            //        imgtemp.MainImage = false;
            //        context.PropiedadesImage.Add(imgtemp);
            //    }
            //}
            //if (!context.Noticias.Any())
            //{
            //    context.Noticias.AddRange(
            //        new Noticia
            //        {
            //            Titulo = "sunt in culpa qui officia deserunt mollit anim id est laborum",
            //            Detalle = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.",
            //            Imagen = "/img/_default/noticia/noticia1.png",
            //            Fecha = "Nov 15, 2024",
            //            Autor = "Redag",                        
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        },
            //        new Noticia
            //        {
            //            Titulo = "sunt in culpa qui officia deserunt mollit anim id est laborum",
            //            Detalle = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.",
            //            Imagen = "/img/_default/noticia/noticia2.png",
            //            Fecha = "Nov 14, 2024",
            //            Autor = "Redag",
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        }
            //    );
            //}
            //if (!context.Inicio.Any())
            //{
            //    context.Inicio.AddRange(
            //        new Inicio
            //        {
            //            Slogan = "Encuentra el espacio perfecto \r\npara tu vida",
            //            SubSlogan = "Descubre una amplia gama de propiedades únicas adaptadas a tus gustos y necesidades. Nuestro portal te conecta con opciones exclusivas para que encuentres tu próximo hogar con facilidad y confianza, todo en un solo lugar.",
            //            Banner = "/img/_default/demo.mp4",
            //            TituloSobreNosotros = "Ofrecemos la mejor \r\nselección de\r\npropiedades.",
            //            DetalleSobreNosotros = "Creemos en mucho más que solo comprar y vender propiedades; creemos en hacer realidad los sueños. Descubre nuestra selección exclusiva de viviendas, adaptadas a tu estilo de vida único.",
            //            ImagenSobreNosotros = "/img/_default/sobrenosotros/about-thumb-06.png",
            //            VideoSobreNosotros = "https://youtu.be/ec_fXMrD7Ow",
            //            TituloDestacado = "Últimas Propiedades",
            //            TituloUltimasPropiedades = "Casas y Propiedades",
            //            TituloPorqueElegirnos = "La propiedad ideal te \r\nestá esperando.",
            //            DetallePorqueElegirnos = "<div class='why-choose-details'>\r\n    <p>\r\n        Lorem dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.\r\n    </p>\r\n</div>\r\n<div class='why-choose-list-wrapper'>\r\n    <div class='why-choose-list-item'>\r\n        <span class='why-choose-list-icon'>\r\n            <i class='icon-calculation'></i>\r\n        </span>\r\n        <div class='why-choose-list-content'>\r\n            <h3 class='title'>Precios competitivos</h3>\r\n            <p>Las propiedades tienen precios competitivos, brindándote la oportunidad de encontrar la mejor opción.</p>\r\n        </div>\r\n    </div>\r\n    <div class='why-choose-list-item'>\r\n        <span class='why-choose-list-icon'>\r\n            <i class='icon-location'></i>\r\n        </span>\r\n        <div class='why-choose-list-content'>\r\n            <h3 class='title'>\r\n                Ubicación privilegiada\r\n            </h3>\r\n            <p> Las ubicaciones privilegiadas suelen contar con un mercado inmobiliario sólido, con alta demanda y disponibilidad limitada.</p>\r\n        </div>\r\n    </div>\r\n    <div class='why-choose-list-item'>\r\n        <span class='why-choose-list-icon'>\r\n            <i class='icon-people'></i>\r\n        </span>\r\n        <div class='why-choose-list-content'>\r\n            <h3 class='title'>Respaldo sólido</h3>\r\n            <p>\r\n                Con años de experiencia a nuestras espaldas, aportamos pericia a cada transacción.\r\n            </p>\r\n        </div>\r\n    </div>\r\n</div>",
            //            ImagenPorque = "/img/_default/sobrenosotros/porque.jpg",
            //            TituloCaracteristicas = "Características\r\nPrincipales",

            //            Caracteristica_Icono1 = "icon-location",
            //            Caracteristica_Titulo1 = "Ubicación privilegiada",
            //            Caracteristica_Detalle1 = "La característica fundamental de cualquier propiedad inmobiliaria es su ubicación. Lorem ipsum dolor sit amet,",

            //            Caracteristica_Icono2 = "icon-modern-living",
            //            Caracteristica_Titulo2 = "Vida moderna",
            //            Caracteristica_Detalle2 = "La calidad de los bienes raíces y los materiales utilizados en la construcción son características fundamentales.",

            //            Caracteristica_Icono3 = "icon-eco-friendly",
            //            Caracteristica_Titulo3 = "Ecológico",
            //            Caracteristica_Detalle3 = "Características como espacios verdes, electrodomésticos eficientes en energía y soluciones ecológicas.",

            //            Caracteristica_Icono4 = "icon-innovation",
            //            Caracteristica_Titulo4 = "Tecnología moderna",
            //            Caracteristica_Detalle4 = "En la era digital actual, las propiedades con características de hogar inteligente y tecnología integrada.",

            //            Caracteristica_Icono5 = "icon-easy-accessibility",
            //            Caracteristica_Titulo5 = "Accesibilidad fácil",
            //            Caracteristica_Detalle5 = "Acceso a centros de transporte, escuelas, instalaciones de salud, centros comerciales y lugares de entretenimiento.",

            //            Caracteristica_Icono6 = "icon-cctv-camera",
            //            Caracteristica_Titulo6 = "Cámaras de seguridad.",
            //            Caracteristica_Detalle6 = "Características como acceso controlado, cámaras de vigilancia, sistemas de intercomunicación y seguridad.",

            //            TituloNoticias = "Últimas Noticias",
            //            TituloFooter = "Te ayudaremos a lograr tu proyecto soñado.",
            //            SubTituloFooter = "Nuestro equipo siempre está aquí para ti. Te ayudamos a encontrar tu proyecto y a ahorrar tu valioso tiempo.",
            //            Estado = true,
            //            FechaModificacion = DateTime.Now
            //        }
            //    );
            //}
            //if (!context.Proyectos.Any())
            //{
            //    context.Proyectos.AddRange(
            //        new Proyecto { Nombre = "Proyecto A", Fecha = DateTime.Now, Estado = true, FechaModificacion = DateTime.Now },
            //        new Proyecto { Nombre = "Proyecto B", Fecha = DateTime.Now, Estado = true, FechaModificacion = DateTime.Now }
            //    );
            //}
            //// Seed Default User if none exist
            //if (!context.Usuarios.Any())
            //{
            //    // Example of adding a default admin user
            //    context.Usuarios.Add(new Usuario
            //    {
            //        NombreUsuario = "admin",
            //        Correo = "admin@example.com",
            //        Contrasena = HashPassword("123"), // Replace with actual hashing
            //        FechaRegistro = DateTime.Now,
            //        Estado = true,
            //        FechaModificacion = DateTime.Now
            //    });
            //}

            //context.SaveChanges();
        }
        // Hashing function for passwords (use a proper library like BCrypt or ASP.NET Identity in real applications)
        private static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
