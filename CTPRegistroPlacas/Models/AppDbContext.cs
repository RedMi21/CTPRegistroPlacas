using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CTPRegistroPlacas.Models
{
    public class AppDbContext : IdentityDbContext<Usuario>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Placa> Placas { get; set; } = null!;
        public DbSet<Incidencia> Incidencias { get; set; } = null!;
        public DbSet<Densidad> Densidades { get; set; } = null!;
        public DbSet<Insumo> Insumos { get; set; } = null!;
        public DbSet<Stock> Stocks { get; set; } = null!;
        public DbSet<Operador> Operadores { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Operador>().HasData(
                new Operador { Id = 1, Nombre = "Renzo" },
                new Operador { Id = 2, Nombre = "Manuel" },
                new Operador { Id = 3, Nombre = "Arpita" },
                new Operador { Id = 4, Nombre = "Rodrigo" }
            );
        }
    }
}