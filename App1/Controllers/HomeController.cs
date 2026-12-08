using App1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace App1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        
    }
}
