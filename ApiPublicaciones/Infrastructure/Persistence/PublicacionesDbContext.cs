using ApiPublicaciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiPublicaciones.Infrastructure.Persistence
{
    public class PublicacionesDbContext : DbContext
    {
        public PublicacionesDbContext(DbContextOptions<PublicacionesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Publicacion> Publicaciones => Set<Publicacion>();

        public DbSet<ImagenPublicacion> ImagenesPublicaciones { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Publicacion>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).ValueGeneratedOnAdd();

                entity.HasMany(p => p.Imagenes)
                      .WithOne(i => i.Publicacion)
                      .HasForeignKey(i => i.PublicacionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.OwnsOne(p => p.CoordenadasUbicacion, coord =>
                {
                    coord.Property(c => c.Latitud).HasColumnName("Latitud");
                    coord.Property(c => c.Longitud).HasColumnName("Longitud");
                });

                entity.Navigation(p => p.CoordenadasUbicacion).IsRequired(false);
            });
        }
    }
}
