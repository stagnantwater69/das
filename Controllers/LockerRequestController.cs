    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using WebApplication1.Data;
    using WebApplication1.Models;

    namespace WebApplication1.Controllers
    {
        public class LockerRequestController : Controller
        {
            private readonly ApplicationDbContext _context;

            public LockerRequestController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: /LockerRequest/Create
            public IActionResult Create()
            {
                return View(); // Shows empty form
            }

        // POST: /LockerRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LockerRequest model, IFormFile StudyLoad)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Handle file upload
            if (StudyLoad != null && StudyLoad.Length > 0)
            {
                var fileName = Path.GetFileName(StudyLoad.FileName);
                var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                var filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await StudyLoad.CopyToAsync(stream);
                }

                model.StudyLoadPath = "/uploads/" + fileName;
            }

            // Set default values
            model.Status = "Pending";
            model.DateRequested = DateTime.Now;
            model.CreatedAt = DateTime.Now;

            // ✅ Automatically create one approver
            model.Approvers = new List<LockerApprover>
            {
                new LockerApprover { Name = "Engr. Jessie Flores", Decision = "Pending" }
            };

            // Add to DB
            _context.LockerRequests.Add(model);
            await _context.SaveChangesAsync(); // EF Core saves both request and approver

            return RedirectToAction(nameof(List));
        }


        // POST: /LockerRequest/UpdateApproverDecision
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApproverDecision(int id, string approverName, string decision)
        {
            // ✅ Query approver table directly
            var approver = await _context.LockerApprovers
                .FirstOrDefaultAsync(a => a.LockerRequestId == id && a.Name == approverName);

            if (approver == null)
                return Json(new { success = false, message = $"Approver '{approverName}' not found for locker request {id}" });

            // Update approver decision
            approver.Decision = decision;
            approver.DecisionDate = DateTime.Now;

            // Update parent LockerRequest status and ApprovedBy
            var lockerRequest = await _context.LockerRequests
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lockerRequest != null)
            {
                lockerRequest.Status = decision == "Approved" ? "Approved" : "Rejected";
                lockerRequest.ApprovedBy = approver.Name;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }



        // GET: /LockerRequest/List
        public IActionResult List()
        {
            var requests = _context.LockerRequests
                                   .Include(r => r.Approvers)
                                   .OrderByDescending(r => r.DateRequested)
                                   .ToList();
            return View(requests);
        }

        // POST: /LockerRequest/Approve/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var req = await _context.LockerRequests
                                    .Include(r => r.Approvers)
                                    .FirstOrDefaultAsync(r => r.Id == id);

            if (req == null)
                return NotFound();

            req.Status = "Approved";
            req.ApprovedBy = "Engr. Jessie Flores";

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // return JSON for AJAX or show error
                return Json(new { success = false, message = ex.Message });
            }

            return Json(new { success = true });
        }


        // GET: /LockerRequest/Details/6
        public async Task<IActionResult> Details(int? id)
            {
                if (id == null)
                    return NotFound();

                var request = await _context.LockerRequests
                                            .FirstOrDefaultAsync(r => r.Id == id);
                if (request == null)
                    return NotFound();

                return View(request);
            }

            // GET: /LockerRequest/Edit/6
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null)
                    return NotFound();

                var request = await _context.LockerRequests.FindAsync(id);
                if (request == null)
                    return NotFound();

                return View(request);
            }

            // POST: /LockerRequest/Edit/6
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, LockerRequest model)
            {
                if (id != model.Id)
                    return NotFound();

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(model);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!_context.LockerRequests.Any(e => e.Id == id))
                            return NotFound();
                        else
                            throw;
                    }
                    return RedirectToAction(nameof(List));
                }
                return View(model);
            }
    }
}
