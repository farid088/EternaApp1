using App1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App1.Configuration
{
    public class PortfolioConfiguration : IEntityTypeConfiguration<Portfolio>
    {
        public void Configure(EntityTypeBuilder<Portfolio> builder)
        {
            builder.ToTable("Portfolios");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Portfolios)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Images)
                .WithOne(i => i.Portfolio)
                .HasForeignKey(i => i.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Portfolio { Id = 1, Name = "App 1", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 1 },
                new Portfolio { Id = 2, Name = "Product 1", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 2 },
                new Portfolio { Id = 3, Name = "Branding 1", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 3 },
                new Portfolio { Id = 4, Name = "Books 1", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 4 },
                new Portfolio { Id = 5, Name = "App 2", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 1 },
                new Portfolio { Id = 6, Name = "Product 2", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 2 },
                new Portfolio { Id = 7, Name = "Branding 2", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 3 },
                new Portfolio { Id = 8, Name = "Books 2", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 4 },
                new Portfolio { Id = 9, Name = "App 3", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 1 },
                new Portfolio { Id = 10, Name = "Product 3", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 2 },
                new Portfolio { Id = 11, Name = "Branding 3", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 3 },
                new Portfolio { Id = 12, Name = "Books 3", Description = "Lorem ipsum, dolor sit amet consectetur", CategoryId = 4 });
        }
    }
}