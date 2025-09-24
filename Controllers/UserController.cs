using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "User")
            {
                return RedirectToAction("Login", "Account");
            }

            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;

            return View(); // Views/User/Index.cshtml
        }

        public IActionResult Dashboard()
        {
            var username = HttpContext.Session.GetString("Username");
            var reservations = _context.Reservations
                                       .Where(r => r.UserId == username)
                                       .ToList();

            return View(reservations); // Shows user's requests
        }

        // GET: Submit reservation
        public IActionResult ReservationForm()
        {
            return View();
        }

        // POST: Submit reservation
        [HttpPost]
        public IActionResult ReservationForm(Reservation model)
        {
            model.UserId = HttpContext.Session.GetString("Username");
            model.Status = "Pending";

            _context.Reservations.Add(model);
            _context.SaveChanges();

            TempData["Message"] = "Reservation submitted! Awaiting approval.";
            return RedirectToAction("Dashboard");
        }
    }
}
