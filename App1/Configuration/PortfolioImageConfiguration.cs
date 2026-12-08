using App1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App1.Configuration
{
    public class PortfolioImageConfiguration : IEntityTypeConfiguration<PortfolioImage>
    {
        public void Configure(EntityTypeBuilder<PortfolioImage> builder)
        {
            builder.ToTable("PortfolioImages");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.ImageUrl)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasData(
                new PortfolioImage { Id = 1, PortfolioId = 1, ImageUrl = "assets/img/portfolio/portfolio-1.webp" },
                new PortfolioImage { Id = 2, PortfolioId = 1, ImageUrl = "assets/img/portfolio/portfolio-2.webp" },
                new PortfolioImage { Id = 3, PortfolioId = 1, ImageUrl = "assets/img/portfolio/portfolio-3.webp" },
                new PortfolioImage { Id = 4, PortfolioId = 2, ImageUrl = "assets/img/portfolio/portfolio-10.webp" },
                new PortfolioImage { Id = 5, PortfolioId = 2, ImageUrl = "assets/img/portfolio/portfolio-11.webp" },
                new PortfolioImage { Id = 6, PortfolioId = 2, ImageUrl = "assets/img/portfolio/portfolio-12.webp" },
                new PortfolioImage { Id = 7, PortfolioId = 3, ImageUrl = "assets/img/portfolio/portfolio-7.webp" },
                new PortfolioImage { Id = 8, PortfolioId = 3, ImageUrl = "assets/img/portfolio/portfolio-8.webp" },
                new PortfolioImage { Id = 9, PortfolioId = 3, ImageUrl = "assets/img/portfolio/portfolio-9.webp" },
                new PortfolioImage { Id = 10, PortfolioId = 4, ImageUrl = "assets/img/portfolio/portfolio-4.webp" },
                new PortfolioImage { Id = 11, PortfolioId = 4, ImageUrl = "assets/img/portfolio/portfolio-5.webp" },
                new PortfolioImage { Id = 12, PortfolioId = 4, ImageUrl = "assets/img/portfolio/portfolio-6.webp" });
        }
    }
}
