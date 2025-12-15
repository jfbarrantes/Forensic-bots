using Microsoft.EntityFrameworkCore;
using LosPatitos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace LosPatitos.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Comercio> Comercios { get; set; }
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<Sinpe> Sinpes { get; set; }
        public DbSet<BitacoraEvento> BitacoraEventos { get; set; }
        public DbSet<ConfiguracionComercio> ConfiguracionComercios { get; set; }
        public DbSet<ReporteMensual> ReportesMensuales { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Comercio>().Property(c => c.TipoIdentificacion).HasConversion<int>();
            modelBuilder.Entity<Comercio>().Property(c => c.TipoComercio).HasConversion<int>();
            modelBuilder.Entity<Comercio>().Property(c => c.Estado).HasConversion<int>();

            modelBuilder.Entity<ConfiguracionComercio>()
                .HasOne(c => c.Comercio)
                .WithOne()
                .HasForeignKey<ConfiguracionComercio>(c => c.IDComercio);

            modelBuilder.Entity<ConfiguracionComercio>()
                .Property(c => c.TipoConfiguracion)
                .HasConversion<int>();

            modelBuilder.Entity<ConfiguracionComercio>()
                .Property(c => c.Estado)
                .HasConversion<int>();
        }
    }
}
