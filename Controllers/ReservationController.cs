using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Reservation/Create
        public IActionResult Create()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (username == null || role != "User")
                return RedirectToAction("Login", "Account");

            return View(); // Only the reservation form
        }

        // POST: /Reservation/Create
        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "User") return RedirectToAction("Login", "Account");

            reservation.UserId = HttpContext.Session.GetString("Username");
            reservation.Status = "Pending";

            _context.Reservations.Add(reservation);
            _context.SaveChanges();

            // Seed approvers
            var approvers = new List<ReservationApprover>
    {
        new ReservationApprover { ReservationId = reservation.Id, Name = "Atty. Virgil B. Villanueva", Decision = "Pending" },
        new ReservationApprover { ReservationId = reservation.Id, Name = "Ms. Nitcy Milagros Apuhin", Decision = "Pending" },
        new ReservationApprover { ReservationId = reservation.Id, Name = "Otelia G. Moho", Decision = "Pending" },
        new ReservationApprover { ReservationId = reservation.Id, Name = "Engr. Jessie Flores", Decision = "Pending" },
        new ReservationApprover { ReservationId = reservation.Id, Name = "Eduardo Hona", Decision = "Pending" }
    };

            _context.ReservationApprovers.AddRange(approvers);
            _context.SaveChanges();

            return RedirectToAction("List");
        }

        // GET: /Reservation/List (User view)
        public IActionResult List()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            var username = HttpContext.Session.GetString("Username");

            // Get only the reservations of the logged-in user
            var reservations = _context.Reservations
                                       .Where(r => r.UserId == username)
                                       .OrderByDescending(r => r.DateNeeded)
                                       .ToList();

            return View(reservations); // Points to List.cshtml
        }

        // GET: /Reservation/Details/{id}
        public IActionResult Details(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "User")
                return RedirectToAction("Login", "Account");

            var username = HttpContext.Session.GetString("Username");

            var reservation = _context.Reservations
                                      .Include(r => r.Approvers) // <-- Include approvers
                                      .FirstOrDefault(r => r.Id == id && r.UserId == username);

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }


        // GET: /Reservation/Edit/{id}
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "User")
                return RedirectToAction("Login", "Account");

            var username = HttpContext.Session.GetString("Username");

            var reservation = _context.Reservations
                .FirstOrDefault(r => r.Id == id && r.UserId == username && r.Status == "Pending" || r.Status == "Rejected");

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }


        // POST: /Reservation/Edit/{id}
        [HttpPost]
        public IActionResult Edit(Reservation reservation)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "User")
                return RedirectToAction("Login", "Account");

            var username = HttpContext.Session.GetString("Username");

            var existing = _context.Reservations
                .FirstOrDefault(r => r.Id == reservation.Id
                                  && r.UserId == username
                                  && (r.Status == "Pending" || r.Status == "Rejected"));

            if (existing == null)
                return NotFound();

            // Update fields
            existing.OrganizationName = reservation.OrganizationName;
            existing.ActivityTitle = reservation.ActivityTitle;
            existing.Speaker = reservation.Speaker;
            existing.Venue = reservation.Venue;
            existing.DateNeeded = reservation.DateNeeded;
            existing.TimeFrom = reservation.TimeFrom;
            existing.TimeTo = reservation.TimeTo;
            existing.Purpose = reservation.Purpose;
            existing.EquipmentNeeded = reservation.EquipmentNeeded;
            existing.SourceOfFunds = reservation.SourceOfFunds;
            existing.NatureOfActivity = reservation.NatureOfActivity;
            existing.Participants = reservation.Participants;

            // If it was Rejected, reset back to Pending
            if (existing.Status == "Rejected")
            {
                existing.Status = "Pending";
            }

            _context.SaveChanges();

            return RedirectToAction("List");
        }


        // GET: /Reservation/Delete/{id}
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "User")
                return RedirectToAction("Login", "Account");

            var username = HttpContext.Session.GetString("Username");

            var reservation = _context.Reservations
                          .FirstOrDefault(r => r.Id == id && r.UserId == username &&
                                               (r.Status == "Pending" || r.Status == "Rejected"));


            if (reservation == null)
                return NotFound();

            return View(reservation); // shows Delete.cshtml
        }


        // POST: /Reservation/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var username = HttpContext.Session.GetString("Username");
            var reservation = _context.Reservations
                          .FirstOrDefault(r => r.Id == id && r.UserId == username &&
                                               (r.Status == "Pending" || r.Status == "Rejected"));

            if (reservation == null)
                return NotFound();

            _context.Reservations.Remove(reservation);
            _context.SaveChanges();

            return RedirectToAction("List");
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null) return NotFound();

            reservation.Status = status;
            _context.SaveChanges();

            return new JsonResult(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApproverDecision(int id, string approverName, string decision)
        {
            var approver = await _context.ReservationApprovers
                .FirstOrDefaultAsync(a => a.ReservationId == id && a.Name == approverName);

            if (approver == null)
                return NotFound();

            approver.Decision = decision;
            approver.DecisionDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // Check all approvers
            var approvers = _context.ReservationApprovers.Where(a => a.ReservationId == id).ToList();
            var reservation = _context.Reservations.First(r => r.Id == id);

            // Count how many have approved
            int approvedCount = approvers.Count(a => a.Decision == "Approved");
            int decidedCount = approvers.Count(a => a.Decision != "Pending"); // number of approvers who have decided

            if (approvedCount >= 3)
            {
                reservation.Status = "Approved";
                reservation.ApprovedBy = string.Join(", ", approvers
                    .Where(a => a.Decision == "Approved")
                    .Select(a => a.Name));
            }
            else if (approvedCount <= 2 && decidedCount > 0 && decidedCount == approvers.Count)
            {
                // Only mark Rejected if all approvers have decided
                reservation.Status = "Rejected";
                reservation.ApprovedBy = string.Join(", ", approvers
                    .Where(a => a.Decision == "Approved")
                    .Select(a => a.Name));
            }
            else
            {
                // Still pending
                reservation.Status = "Pending";
                reservation.ApprovedBy = string.Join(", ", approvers
                    .Where(a => a.Decision == "Approved")
                    .Select(a => a.Name));
            }

            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }



        // First, add this action to your ReservationController to debug what's in the database
        [HttpGet]
        public async Task<IActionResult> DebugApprovers(int id)
        {
            var approvers = await _context.ReservationApprovers
                .Where(a => a.ReservationId == id)
                .ToListAsync();

            var result = approvers.Select(a => new {
                a.Id,
                a.ReservationId,
                a.Name,
                a.Decision,
                a.DecisionDate
            });

            return Json(result);
        }

        // Also add this method to check and create missing approvers
        [HttpPost]
        public async Task<IActionResult> EnsureApprovers(int reservationId)
        {
            try
            {
                // Check if reservation exists
                var reservation = await _context.Reservations.FindAsync(reservationId);
                if (reservation == null)
                {
                    return NotFound(new { success = false, message = "Reservation not found" });
                }

                // Check existing approvers
                var existingApprovers = await _context.ReservationApprovers
                    .Where(a => a.ReservationId == reservationId)
                    .ToListAsync();

                // Define the required approvers (must match HTML exactly)
                var requiredApprovers = new List<string>
        {
            "Atty. Virgil B. Villanueva",
            "Ms. Nitcy Milagros Apuhin",
            "Otelia G. Moho",
            "Engr. Jessie Flores",
            "Eduardo Hona"
        };

                // Find missing approvers
                var existingNames = existingApprovers.Select(a => a.Name).ToList();
                var missingApprovers = requiredApprovers.Where(name => !existingNames.Contains(name)).ToList();

                // Create missing approvers
                if (missingApprovers.Any())
                {
                    var newApprovers = missingApprovers.Select(name => new ReservationApprover
                    {
                        ReservationId = reservationId,
                        Name = name,
                        Decision = "Pending"
                    }).ToList();

                    _context.ReservationApprovers.AddRange(newApprovers);
                    await _context.SaveChangesAsync();

                    return Json(new
                    {
                        success = true,
                        message = $"Created {missingApprovers.Count} missing approvers",
                        createdApprovers = missingApprovers
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "All approvers already exist",
                    existingApprovers = existingNames
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error ensuring approvers",
                    error = ex.Message
                });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            var reservation = _context.Reservations
                .FirstOrDefault(r => r.Id == id && r.UserId == username &&
                                     (r.Status == "Pending" || r.Status == "Rejected" || r.Status == "Approved"));

            if (reservation == null)
                return NotFound();

            reservation.Status = "Cancelled";
            _context.SaveChanges();

            return RedirectToAction("List");
        }




        [HttpGet]
        public IActionResult GetStatus(int id)
        {
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null)
                return NotFound();

            return Content(reservation.Status); // return plain text status
        }

        


    }
}
