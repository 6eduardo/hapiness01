using Happiness.Date;
using Microsoft.AspNetCore.Mvc;

namespace Happiness.Controllers
{
    public class UserController(AppDbContext? context) : Controller
    {
        private readonly AppDbContext? _context = context;

       
        public IActionResult Index()
        {
            
            return View();
        }
    }
}
