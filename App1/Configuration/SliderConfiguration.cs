using App1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App1.Configuration
{
    public class SliderConfiguration: IEntityTypeConfiguration<Slider>
    {
        public void Configure(EntityTypeBuilder<Slider> builder)
        {
           
            builder.Property(s => s.Title).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Description).IsRequired().HasMaxLength(500);
            builder.Property(s => s.ButtonLink).IsRequired().HasMaxLength(200);
            builder.Property(s => s.ImageUrl).IsRequired().HasMaxLength(200);
            builder.HasData(
                new Slider
                {
                    Id = 1,
                    Title = "Welcome to <span>Eterna</span>",
                    Description = "Discover the beauty of our products and services.",
                    ButtonLink = "/products",
                    ImageUrl = "assets/img/hero-carousel/hero-carousel-1.jpg"
                },
                new Slider
                {
                    Id = 2,
                    Title = "Quality You Can Trust",
                    Description = "Experience the best quality in every product we offer.",
                    ButtonLink = "/about",
                    ImageUrl = "assets/img/hero-carousel/hero-carousel-2.jpg"
                },
                new Slider
                {
                    Id = 3,
                    Title = "Join Our Community",
                    Description = "Be a part of our growing community and stay updated.",
                    ButtonLink = "/contact",
                    ImageUrl = "assets/img/hero-carousel/hero-carousel-3.jpg"
                }
            );
            
        }
    }
}



