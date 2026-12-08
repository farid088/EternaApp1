using App1.Models;
using Microsoft.EntityFrameworkCore;

namespace App1.DAL
{
    public class AppDbContext:DbContext
    {
        public DbSet<Slider> Sliders { get; set; } = null!;
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
