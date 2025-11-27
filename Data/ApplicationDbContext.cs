using Microsoft.EntityFrameworkCore;
using GestionProductosDeportivos.Models;
namespace GestionProductosDeportivos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relación
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Datos semilla (seed data)
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Fútbol", Descripcion = "Productos de fútbol" },
                new Categoria { Id = 2, Nombre = "Baloncesto", Descripcion = "Productos de baloncesto" },
                new Categoria { Id = 3, Nombre = "Natación", Descripcion = "Productos de natación" }
            );
        }
    }
}
