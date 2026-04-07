using GestaoTI.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace GestaoTI.Infrastructure.Data.Entity
{
    public class GestaoDbContext : DbContext
    {
        public GestaoDbContext(DbContextOptions<GestaoDbContext> options) : base(options) { }

        public DbSet<Equipament> Equipaments { get; set; }
        public DbSet<Desktop> Desktops { get; set; }
        public DbSet<Peripheral> Peripherals { get; set; }
        public DbSet<Users> Users { get; set; }

        public DbSet<Login> Login { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestaoDbContext).Assembly);
        }

    }
}
