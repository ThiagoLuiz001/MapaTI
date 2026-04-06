using GestaoTI.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace GestaoTI.Infrastructure.Data.Entity
{
    public class GestaoDbContext : DbContext
    {
        public GestaoDbContext(DbContextOptions<GestaoDbContext> options) : base(options) { }

        public DbSet<Equipament> Equipaments { get; set; }
        public DbSet<Desktop> Desktops { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestaoDbContext).Assembly);
        }

    }
}
