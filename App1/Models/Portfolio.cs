namespace App1.Models
{
    public class Portfolio
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<PortfolioImage> Images { get; set; } = new List<PortfolioImage>();
    }
}
