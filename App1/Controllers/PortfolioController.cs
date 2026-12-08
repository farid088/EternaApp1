using App1.DAL;
using App1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App1.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly AppDbContext _context;

        public PortfolioController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new PortfolioVm
            {
                Portfolios = await _context.Portfolios
                    .Include(p => p.Category)
                    .AsNoTracking()
                    .ToListAsync(),
                Categories = await _context.Categories
                    .AsNoTracking()
                    .ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var portfolio = await _context.Portfolios
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (portfolio is null)
            {
                return NotFound();
            }

            return View(portfolio);
        }
    }
}
