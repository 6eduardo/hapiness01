using Happiness.Date;
using Happiness.Models.Users;
using Microsoft.AspNetCore.Mvc;

namespace Happiness.Controllers
{
    
    public class RestaurantController: Controller
    {
        private readonly AppDbContext _context;

        public RestaurantController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            var userTypeStr = HttpContext.Session.GetString("UserType");

            if (userId != null &&
                userTypeStr != null &&
                Enum.TryParse<UserType>(userTypeStr, out UserType userType) &&
                userType == UserType.AdminRestaurant)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
            
        }
    }
}
