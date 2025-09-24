using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Linq;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;

            // Ensure default admin exists
            if (!_context.Accounts.Any(a => a.Username == "admin"))
            {
                var admin = new Account
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"), // securely store admin
                    Role = "Admin"
                };

                _context.Accounts.Add(admin);
                _context.SaveChanges();
            }
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var account = _context.Accounts.SingleOrDefault(a => a.Username == model.Username);

            if (account != null && VerifyPassword(model.Password, account.PasswordHash))
            {
                HttpContext.Session.SetString("Username", account.Username);
                HttpContext.Session.SetString("Role", account.Role);

                return account.Role == "Admin"
                    ? RedirectToAction("Index", "Admin")
                    : RedirectToAction("Index", "User");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (_context.Accounts.Any(a => a.Username == model.Username))
            {
                ViewBag.Error = "Username already exists.";
                return View();
            }

            var newAccount = new Account
            {
                Username = model.Username,
                PasswordHash = HashPassword(model.Password), // secure hash
                Role = "User"
            };

            _context.Accounts.Add(newAccount);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        #region Helpers
        private string HashPassword(string password)
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return $"{Convert.ToBase64String(salt)}.{hashed}";
        }

        private bool VerifyPassword(string enteredPassword, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 2) return false;

            var salt = Convert.FromBase64String(parts[0]);
            var storedPassword = parts[1];

            string enteredHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: enteredPassword,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return storedPassword == enteredHash;
        }
        #endregion
    }
}
