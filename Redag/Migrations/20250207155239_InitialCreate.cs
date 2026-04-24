using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Redag.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaracteristicaInicio",
                columns: table => new
                {
                    IdCaracteristica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TituloSector = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClaseIcono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaracteristicaInicio", x => x.IdCaracteristica);
                });

            migrationBuilder.CreateTable(
                name: "Contactanos",
                columns: table => new
                {
                    IdContactanos = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TelefonoPrincipal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TelefonoSecundario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailPrincipal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailSecundario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HorarioAtencion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GoogleMapUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailRecepcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    URL_Instagram = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    URL_Facebook = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    URL_X = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    URL_LinkedIn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    URL_YouTube = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactanos", x => x.IdContactanos);
                });

            migrationBuilder.CreateTable(
                name: "Footer",
                columns: table => new
                {
                    IdFooter = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UltimoSlogan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetalleSlogan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MensajeSuscripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumeroTelefonico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TextoAdicional = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Footer", x => x.IdFooter);
                });

            migrationBuilder.CreateTable(
                name: "Inicio",
                columns: table => new
                {
                    IdInicio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slogan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubSlogan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banner = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloSobreNosotros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetalleSobreNosotros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagenSobreNosotros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VideoSobreNosotros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloDestacado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloUltimasPropiedades = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloPorqueElegirnos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetallePorqueElegirnos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagenPorque = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloCaracteristicas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono5 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo5 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle5 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Icono6 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Titulo6 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caracteristica_Detalle6 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloNoticias = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TituloFooter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubTituloFooter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inicio", x => x.IdInicio);
                });

            migrationBuilder.CreateTable(
                name: "MensajesContactanos",
                columns: table => new
                {
                    IdMensaje = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajesContactanos", x => x.IdMensaje);
                });

            migrationBuilder.CreateTable(
                name: "Noticias",
                columns: table => new
                {
                    IdNoticia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Noticias", x => x.IdNoticia);
                });

            migrationBuilder.CreateTable(
                name: "Propiedades",
                columns: table => new
                {
                    IdPropiedad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdProyecto = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumeroHabitaciones = table.Column<int>(type: "int", nullable: false),
                    NumeroDormitorios = table.Column<int>(type: "int", nullable: false),
                    NumeroBanos = table.Column<int>(type: "int", nullable: false),
                    Dimensiones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Caracteristicas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GoogleMapUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Destacada = table.Column<bool>(type: "bit", nullable: false),
                    MostrarInicio = table.Column<bool>(type: "bit", nullable: false),
                    Home_Destacado = table.Column<bool>(type: "bit", nullable: false),
                    Home_Propiedad = table.Column<bool>(type: "bit", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propiedades", x => x.IdPropiedad);
                });

            migrationBuilder.CreateTable(
                name: "Proyectos",
                columns: table => new
                {
                    IdProyecto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proyectos", x => x.IdProyecto);
                });

            migrationBuilder.CreateTable(
                name: "SobreNosotros",
                columns: table => new
                {
                    IdSobreNosotros = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SobreNosotros", x => x.IdSobreNosotros);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                });

            migrationBuilder.CreateTable(
                name: "PropiedadesImage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPropiedad = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainImage = table.Column<bool>(type: "bit", nullable: false),
                    PropiedadIdPropiedad = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropiedadesImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropiedadesImage_Propiedades_PropiedadIdPropiedad",
                        column: x => x.PropiedadIdPropiedad,
                        principalTable: "Propiedades",
                        principalColumn: "IdPropiedad");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadesImage_PropiedadIdPropiedad",
                table: "PropiedadesImage",
                column: "PropiedadIdPropiedad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaracteristicaInicio");

            migrationBuilder.DropTable(
                name: "Contactanos");

            migrationBuilder.DropTable(
                name: "Footer");

            migrationBuilder.DropTable(
                name: "Inicio");

            migrationBuilder.DropTable(
                name: "MensajesContactanos");

            migrationBuilder.DropTable(
                name: "Noticias");

            migrationBuilder.DropTable(
                name: "PropiedadesImage");

            migrationBuilder.DropTable(
                name: "Proyectos");

            migrationBuilder.DropTable(
                name: "SobreNosotros");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Propiedades");
        }
    }
}
