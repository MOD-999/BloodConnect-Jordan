using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnect_Jordan.ViewModels;
using BloodConnectJordan.Models;
using BloodConnectJordan.Security;
using Microsoft.EntityFrameworkCore;

namespace BloodConnect_Jordan.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This email is already Registered.");
                return View(model);
            }

            try
            {
                // Hash the password
                var passwordHasher = new PasswordHasher();
                string passwordHash = passwordHasher.HashPassword(model.Password);

                // Create new user
                User newUser = new User(model.Email,passwordHash,model.Name,"User",model.Age,model.BloodType,model.Phone,model.City);

                // Add to database
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                // Redirect to login or success page
                TempData["SuccessMessage"] = "Registration successful! Please log in.";
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                // Log the exception
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model);

            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
