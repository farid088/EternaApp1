using App1.Models;
using Microsoft.EntityFrameworkCore;

namespace App1.DAL
{
    public class AppDbContext:DbContext
    {
        public DbSet<Slider> Sliders { get; set; } = null!;
        public DbSet<Features> Features { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Portfolio> Portfolios { get; set; } = null!;
        public DbSet<PortfolioImage> PortfolioImages { get; set; } = null!;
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
