using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;

namespace WebApplication1.Controllers
{
    public class GatePassController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GatePassController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /GatePass/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GatePass gatePass)
        {
            if (ModelState.IsValid)
            {
                // ✅ Seed approvers with Pending when creating
                gatePass.Approvers = new List<GatePassApprover>
        {
            new GatePassApprover { Name = "Atty.Al-Shwaid Ishmael", Decision = "Pending" },
            new GatePassApprover { Name = "Engr. Jessie Flores", Decision = "Pending" },
            new GatePassApprover { Name = "Ofelia G. Maña", Decision = "Pending" }
        };

                gatePass.Status = "Pending"; // default status
                gatePass.ApprovalDate = null;
                gatePass.ApprovedBy = null;

                _context.Add(gatePass);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index)); // or wherever you want to go after saving
            }

            return View(gatePass);
        }




        // GET: /GatePass/List
        public IActionResult List()
        {
            var username = HttpContext.Session.GetString("Username");
            var gatePasses = _context.GatePass
                .Include(g => g.Approvers)
                .Where(g => g.UserId == username)
                .OrderByDescending(g => g.CreatedAt)
                .ToList();

            return View(gatePasses);
        }

        // GET: /GatePass/Details/{id}
        public IActionResult Details(int id)
        {
            var gatePass = _context.GatePass
                .Include(g => g.Approvers)
                .FirstOrDefault(g => g.Id == id);

            if (gatePass == null)
                return NotFound();

            return View(gatePass);
        }

        // Optional: Approve or reject by approver
        [HttpPost]
        public IActionResult Approve(int approverId, string decision)
        {
            var approver = _context.GatePassApprovers
                .Include(a => a.GatePass)
                .FirstOrDefault(a => a.Id == approverId);

            if (approver == null)
                return NotFound();

            approver.Decision = decision;
            approver.DecisionDate = DateTime.Now;

            var gatePass = approver.GatePass;

            // ✅ Update ApprovedBy
            gatePass.ApprovedBy = string.Join(", ",
                gatePass.Approvers
                    .Where(a => a.Decision == "Approved")
                    .Select(a => a.Name)
            );

            // ✅ Update status
            if (gatePass.Approvers.All(a => a.Decision == "Approved"))
            {
                gatePass.Status = "Approved";
                gatePass.AdminApproved = true;
                gatePass.ApprovalDate = DateTime.Now;
            }
            else if (gatePass.Approvers.Any(a => a.Decision == "Rejected"))
            {
                gatePass.Status = "Rejected";
                gatePass.AdminApproved = false;
            }
            else
            {
                gatePass.Status = "Pending";
            }

            _context.SaveChanges();
            return RedirectToAction("List");
        }


        // GET: /GatePass/Edit/{id}
        public IActionResult Edit(int id)
        {
            var username = HttpContext.Session.GetString("Username");
            var gatePass = _context.GatePass
                .Include(g => g.Approvers)
                .FirstOrDefault(g => g.Id == id && g.UserId == username);

            if (gatePass == null)
                return NotFound();

            return View(gatePass);
        }

        // POST: /GatePass/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, GatePass updatedGatePass, IFormFile StudyLoadFile, IFormFile RegistrationFile)
        {
            var username = HttpContext.Session.GetString("Username");
            var gatePass = _context.GatePass.FirstOrDefault(g => g.Id == id && g.UserId == username);

            if (gatePass == null)
                return NotFound();

            // Update editable fields
            gatePass.FullName = updatedGatePass.FullName;
            gatePass.Address = updatedGatePass.Address;
            gatePass.StaffType = updatedGatePass.StaffType;
            gatePass.Department = updatedGatePass.Department;
            gatePass.CourseYear = updatedGatePass.CourseYear;
            gatePass.VehiclePlateNo = updatedGatePass.VehiclePlateNo;
            gatePass.RegistrationExpiryDate = updatedGatePass.RegistrationExpiryDate;
            gatePass.VehicleType = updatedGatePass.VehicleType;
            gatePass.Maker = updatedGatePass.Maker;
            gatePass.Color = updatedGatePass.Color;

            // Ensure uploads folder exists
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            // Handle StudyLoad file re-upload
            if (StudyLoadFile != null)
            {
                var studyLoadPath = Path.Combine("uploads", $"{Guid.NewGuid()}_{StudyLoadFile.FileName}");
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", studyLoadPath);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    StudyLoadFile.CopyTo(stream);
                }
                gatePass.StudyLoadFile = studyLoadPath;
            }

            // Handle Registration file re-upload
            if (RegistrationFile != null)
            {
                var regPath = Path.Combine("uploads", $"{Guid.NewGuid()}_{RegistrationFile.FileName}");
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", regPath);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    RegistrationFile.CopyTo(stream);
                }
                gatePass.RegistrationFile = regPath;
            }

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Gate Pass updated successfully!";
            return RedirectToAction("List");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApproverDecision(int id, string approverName, string decision)
        {
            var approver = await _context.GatePassApprovers
                .FirstOrDefaultAsync(a => a.GatePassId == id && a.Name == approverName);

            if (approver == null)
                return NotFound();

            // Update approver decision
            approver.Decision = decision;
            approver.DecisionDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // Fetch all approvers for this GatePass
            var approvers = await _context.GatePassApprovers
                .Where(a => a.GatePassId == id)
                .ToListAsync();

            var gatePass = await _context.GatePass.FirstAsync(g => g.Id == id);

            // Count approvals & decisions
            int approvedCount = approvers.Count(a => a.Decision == "Approved");
            int decidedCount = approvers.Count(a => a.Decision != "Pending");

            if (approvedCount >= 2) // ✅ adjust threshold if you want (e.g., need at least 2 approvals)
            {
                gatePass.Status = "Approved";
                gatePass.ApprovedBy = string.Join(", ",
                    approvers.Where(a => a.Decision == "Approved").Select(a => a.Name));
                gatePass.ApprovalDate = DateTime.Now;
            }
            else if (approvedCount < 2 && decidedCount > 0 && decidedCount == approvers.Count)
            {
                // Everyone has decided but fewer than 2 approvals
                gatePass.Status = "Rejected";
                gatePass.ApprovedBy = string.Join(", ",
                    approvers.Where(a => a.Decision == "Approved").Select(a => a.Name));
                gatePass.ApprovalDate = DateTime.Now;
            }
            else
            {
                // Still pending until more decisions
                gatePass.Status = "Pending";
                gatePass.ApprovedBy = string.Join(", ",
                    approvers.Where(a => a.Decision == "Approved").Select(a => a.Name));
            }

            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }


        [HttpPost]
        public IActionResult UpdateGatePassStatus(int id, string decision)
        {
            var gatePass = _context.GatePass.FirstOrDefault(g => g.Id == id);
            if (gatePass == null)
                return NotFound();

            var username = HttpContext.Session.GetString("Username");

            if (decision == "Approved")
            {
                gatePass.Status = "Approved";
                gatePass.AdminApproved = true;
                gatePass.ApprovedBy = username ?? "Admin"; // ✅ set approver name
            }
            else if (decision == "Rejected")
            {
                gatePass.Status = "Rejected";
                gatePass.AdminApproved = false;
                gatePass.ApprovedBy = username ?? "Admin"; // ✅ still set approver
            }
            else if (decision == "Cancelled")
            {
                gatePass.Status = "Cancelled";
                gatePass.ApprovedBy = username ?? "System";
            }

            _context.SaveChanges();

            return RedirectToAction("ProcessedGatePass");
        }


    }
}
