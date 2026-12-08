using App1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App1.Configuration
{
    public class FeaturesConfiguration:IEntityTypeConfiguration<Features>
    {
        public void Configure(EntityTypeBuilder<Features> builder)
        {
            builder.Property(f => f.Title).IsRequired().HasMaxLength(100);
            builder.Property(f => f.Description).IsRequired().HasMaxLength(500);
            builder.Property(f => f.Icon).IsRequired().HasMaxLength(100);
            builder.HasData(
                new Features
                {
                    Id = 1,
                    Title = "Fast Delivery",
                    Description = "Get your products delivered in record time with our efficient logistics.",
                    Icon = "bi bi-truck"
                },
                new Features
                {
                    Id = 2,
                    Title = "Quality Products",
                    Description = "We offer only the best quality products to ensure customer satisfaction.",
                    Icon = "bi bi-award"
                },
                new Features
                {
                    Id = 3,
                    Title = "24/7 Support",
                    Description = "Our support team is available around the clock to assist you with any issues.",
                    Icon = "bi bi-headset"
                }
            );
        }
    }
}
