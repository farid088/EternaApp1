namespace App1.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }=null!;

        public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    }
}
