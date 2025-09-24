using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebApplication1.Data;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.ViewModels;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Dashboard action
        public IActionResult Dashboard()
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);

            var model = new AdminDashboardViewModel
            {
                PendingReservations = _context.Reservations.Count(r => r.Status == "Pending"),
                TotalSubmittedReservations = _context.Reservations.Count(r => r.CreatedAt >= startOfWeek),

                GatePassPending = _context.GatePass.Count(g => g.Status == "Pending"),
                GatePassToday = _context.GatePass.Count(g => g.CreatedAt.Date == today),

                LockerPending = _context.LockerRequests.Count(l => l.Status == "Pending"),
                LockerAvailable = _context.LockerRequests.Count(l => l.Status == "Available"),

                RecentActivities = _context.ActivityLogs
                    .OrderByDescending(a => a.Timestamp)
                    .Take(5)
                    .Select(a => new ActivityLog
                    {
                        Title = a.Description,
                        User = a.User,
                        TimeAgo = EF.Functions.DateDiffMinute(a.Timestamp, DateTime.Now) + " minutes ago",
                        Type = a.Type
                    }).ToList()
            };


            return View(model); // Views/Admin/Dashboard.cshtml
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);

            var model = new AdminDashboardViewModel
            {
                PendingReservations = _context.Reservations.Count(r => r.Status == "Pending"),
                TotalSubmittedReservations = _context.Reservations.Count(r => r.CreatedAt >= startOfWeek),

                GatePassPending = _context.GatePass.Count(g => g.Status == "Pending"),
                GatePassToday = _context.GatePass.Count(g => g.CreatedAt.Date == today),

                LockerPending = _context.LockerRequests.Count(l => l.Status == "Pending"),
                LockerAvailable = _context.LockerRequests.Count(l => l.Status == "Available"),

                RecentActivities = _context.ActivityLogs
                    .OrderByDescending(a => a.Timestamp)
                    .Take(5)
                    .Select(a => new ActivityLog
                    {
                        Title = a.Description,
                        User = a.User,
                        TimeAgo = EF.Functions.DateDiffMinute(a.Timestamp, DateTime.Now) + " minutes ago",
                        Type = a.Type
                    }).ToList()
            };


            return View(model);
        }




        // GET: /Admin/List
        public IActionResult List()
        {
            var reservations = _context.Reservations
                                       .Where(r => r.Status == "Pending")
                                       .ToList();
            return View(reservations);
        }

        // Approve or reject a reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveReservation(int reservationId)
        {
            var reservation = _context.Reservations
                                      .Include(r => r.Approvers) // Include the approvers
                                      .FirstOrDefault(r => r.Id == reservationId);

            if (reservation == null) return NotFound();

            var approverName = HttpContext.Session.GetString("Username");

            // Check if this user already approved
            var existing = reservation.Approvers.FirstOrDefault(a => a.Name == approverName);
            if (existing == null)
            {
                reservation.Approvers.Add(new ReservationApprover
                {
                    Name = approverName,
                    Decision = "Approved",
                    DecisionDate = DateTime.Now,
                    ReservationId = reservation.Id
                });
            }
            else
            {
                existing.Decision = "Approved";
                existing.DecisionDate = DateTime.Now;
            }

            // Count approvals
            int totalApproved = reservation.Approvers.Count(a => a.Decision == "Approved");

            // Update reservation status based on approval count
            if (totalApproved >= 3)
            {
                reservation.Status = "Approved";
                reservation.ApprovalDate = DateTime.Now;
                reservation.ApprovedBy = string.Join(", ",
                    reservation.Approvers
                               .Where(a => a.Decision == "Approved")
                               .Select(a => a.Name));
            }
            else if (totalApproved <= 2)
            {
                reservation.Status = "Rejected"; // auto-reject if approvals ≤ 2
                reservation.ApprovalDate = DateTime.Now;
                reservation.ApprovedBy = string.Join(", ",
                    reservation.Approvers
                               .Where(a => a.Decision == "Approved")
                               .Select(a => a.Name));
            }

            _context.SaveChanges();
            return Ok();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectReservation(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation != null)
            {
                reservation.Status = "Rejected";
                reservation.ApprovedBy = HttpContext.Session.GetString("Username");
                reservation.ApprovalDate = DateTime.Now;
                _context.SaveChanges();
                return Ok();
            }
            return NotFound();
        }

        // GET: Admin/ProcessedReservations
        public IActionResult ProcessedReservations()
        {
            // Fetch reservations that are not pending
            var processedReservations = _context.Reservations
                .Where(r => r.Status == "Approved" || r.Status == "Rejected" || r.Status == "Cancelled")
                .OrderByDescending(r => r.DateNeeded)
                .ToList();

            return View(processedReservations);
        }

        // POST: Admin/DeleteProcessedReservation
        [HttpPost]
        public IActionResult DeleteProcessedReservation(int id)
        {
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                _context.SaveChanges();
            }

            return RedirectToAction("ProcessedReservations");
        }

        // GET: /Admin/GatePassList
        public async Task<IActionResult> GatePassList()
        {
            var gatePasses = await _context.GatePass
                .Include(g => g.Approvers)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            return View(gatePasses);
        }

        // GET: /Admin/ProcessedGatePass
        public IActionResult ProcessedGatePass()
        {
            var processedGatePasses = _context.GatePass
                .Where(g => g.Status != "Pending") // only approved/rejected/cancelled
                .ToList();

            return View(processedGatePasses);
        }

        // POST: /Admin/DeleteProcessedGatePass
        [HttpPost]
        public IActionResult DeleteProcessedGatePass(int id)
        {
            var gatePass = _context.GatePass.FirstOrDefault(g => g.Id == id);
            if (gatePass != null)
            {
                _context.GatePass.Remove(gatePass);
                _context.SaveChanges();
            }
            return RedirectToAction("ProcessedGatePass");
        }

        // GET: /Admin/LockerRequestList
        public IActionResult LockerRequestList()
        {
            var lockerRequests = _context.LockerRequests
                                         .Where(l => l.Status == "Pending")
                                         .OrderByDescending(l => l.DateRequested) // <-- corrected
                                         .ToList();

            return View(lockerRequests); // Views/Admin/LockerRequestList.cshtml
        }

        // GET: /Admin/ProcessedLockers
        public IActionResult ProcessedLockers()
        {
            var processedLockers = _context.LockerRequests
                                           .Where(l => l.Status != "Pending")
                                           .OrderByDescending(l => l.DateRequested)
                                           .ToList();

            return View("ProcessedLockers", processedLockers);
        }




    }
}
