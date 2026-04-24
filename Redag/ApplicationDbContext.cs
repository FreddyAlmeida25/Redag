using Microsoft.EntityFrameworkCore;
using Redag.Models;

namespace Redag
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor to accept DbContextOptions
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for your tables
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Propiedad> Propiedades { get; set; }
        public DbSet<PropiedadImage> PropiedadesImage { get; set; }
        public DbSet<Noticia> Noticias { get; set; }
        public DbSet<Contactanos> Contactanos { get; set; }
        public DbSet<MensajeContactanos> MensajesContactanos { get; set; }
        public DbSet<SobreNosotros> SobreNosotros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Inicio> Inicio { get; set; }
        public DbSet<CaracteristicaInicio> CaracteristicaInicio { get; set; }
        public DbSet<Footer> Footer { get; set; }

        // Optional: OnModelCreating for additional configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            //{
            //    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            //}

            // Explicit primary key configurations
            modelBuilder.Entity<Proyecto>().HasKey(p => p.IdProyecto);
            modelBuilder.Entity<Propiedad>().HasKey(p => p.IdPropiedad);
            modelBuilder.Entity<Noticia>().HasKey(n => n.IdNoticia);
            modelBuilder.Entity<Contactanos>().HasKey(c => c.IdContactanos);
            modelBuilder.Entity<MensajeContactanos>().HasKey(mc => mc.IdMensaje);
            modelBuilder.Entity<SobreNosotros>().HasKey(sn => sn.IdSobreNosotros);
            modelBuilder.Entity<Usuario>().HasKey(u => u.IdUsuario);
            modelBuilder.Entity<Inicio>().HasKey(u => u.IdInicio);
            modelBuilder.Entity<CaracteristicaInicio>().HasKey(u => u.IdCaracteristica);
            modelBuilder.Entity<Footer>().HasKey(u => u.IdFooter);

            //modelBuilder.Entity<Propiedad>()
            //    .HasOne<Proyecto>()
            //    .WithMany()
            //    .HasForeignKey(p => p.IdProyecto)
            //    .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PropiedadImage>().ToTable("PropiedadesImage");
        }
    }
}