using Happiness.Date;
using Happiness.Models.Restaurant;
using Happiness.Models.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Happiness.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context; 
        }

        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                return Json(new { error = "Email e senha são obrigatórios!" });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
            {
                return Json(new { error = "Email ou senha incorretos!" });
            }

            HttpContext.Session.SetInt32("UserID", user.UserId);
            HttpContext.Session.SetString("UserType", user.UserType.ToString()!);


            string redirectUrl = user.UserType switch
            {
                UserType.AdminRestaurant => Url.Action("Dashboard", "Restaurant")!,
                UserType.DeliveryMan => Url.Action("Dashboard", "Driver")!,
                UserType.AdminGlobal => Url.Action("Dashboard", "Admin")!,
                UserType.Customer => Url.Action("Index", "Home")!,
                _ => Url.Action("Index", "Home")!
            };


            return Json(new { redirectUrl });

        }


        public IActionResult RegisterRestaurant()
        {
            return View();
        }

        //Registro de restaurante
        [HttpPost]
        public async Task<IActionResult> RegisterRestaurant(
            string Name,
            string Email,
            string Phone,
            string StorageName,
            string Address,
            IFormFile ProfileImage,
            string Password)
        {
            //Salvar a imagem
            string imagePath = "";
            if (ModelState.IsValid)
            {
                
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    var fileName = Path.GetFileName(ProfileImage.FileName);
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image/restaurants");
                    if (!Directory.Exists(uploads))
                        Directory.CreateDirectory(uploads);

                    var filePath = Path.Combine(uploads, fileName);
                    using var fileStream = new FileStream(filePath, FileMode.Create);
                    await ProfileImage.CopyToAsync(fileStream);

                    imagePath = "/image/restaurants/" + fileName;
                }
            }

            // Criar usuário
            var user = new User
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password),
                UserType = UserType.AdminRestaurant
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Criar restaurante
            var restaurant = new Restaurant
            {
                StorageName = StorageName,
                Address = Address,
                LogoUrl = imagePath,
                Status = false,
                UserID = user.UserId
            };

            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetInt32("UserID", user.UserId);
            HttpContext.Session.SetString("UserType", user.UserType.ToString()!);

            return RedirectToAction("Dashboard", "Restaurant");
        }

        public IActionResult RegisterDriver()
        {
            return View();
        }

        public IActionResult RegisterCustomer()
        {
            return View();
        }
    }

}
