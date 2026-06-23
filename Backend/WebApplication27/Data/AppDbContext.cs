using Microsoft.EntityFrameworkCore;
using WebApplication27.Models;
namespace WebApplication27.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=WebApplication27;TrustServerCertificate=True;");
        }

        public DbSet<Usuarios> usuarios { get; set; }
        public DbSet<Cripto> cripto { get; set; }
        public DbSet<Cartera> cartera { get; set; }
        public DbSet<Transaccion> transaccion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cartera>()
                .Property(c => c.cantidad)
                .HasPrecision(18, 8);

            modelBuilder.Entity<Transaccion>()
                .Property(t => t.cantidad)
                .HasPrecision(18, 8);

            modelBuilder.Entity<Transaccion>()
                .Property(t => t.precio)
                .HasPrecision(18, 8);
        }
    }
}
