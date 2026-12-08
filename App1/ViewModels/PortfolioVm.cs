using App1.Models;

namespace App1.ViewModels
{
    public class PortfolioVm
    {
        public List<Portfolio> Portfolios { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}
