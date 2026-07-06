using ComplaintManagementSystem.Data;
using ComplaintManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Complaints()
        {
            var complaints = await _context.Complaints.Include(c => c.User).ToListAsync();
            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> Resolve(int id)
        {
            var complaint =await _context.Complaints.FirstOrDefaultAsync(x => x.Id == id);

            if (complaint == null)
                return NotFound();
            return View(complaint);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolve(int id, string resolutionComment)
        {
            var complaint = await _context.Complaints.FindAsync(id);

            if (complaint == null)
                return NotFound();

            complaint.Status = ComplaintStatus.Resolved;

            complaint.ResolutionComment = resolutionComment;

            complaint.UpdatedDate = DateTime.Now;

            _context.ComplaintHistories.Add(
                new ComplaintHistory
                {
                    ComplaintId = complaint.Id,
                    Action = "Complaint Resolved",
                    PerformedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now
                });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Complaints));
        }

        public async Task<IActionResult> Close(int id)
        {
            var complaint = await _context.Complaints.FindAsync(id);

            if (complaint == null)
                return NotFound();

            complaint.Status = ComplaintStatus.Closed;

            _context.ComplaintHistories.Add(
                new ComplaintHistory
                {
                    ComplaintId = complaint.Id,
                    Action = "Complaint Closed",
                    PerformedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now
                });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Complaints));
        }
        public async Task<IActionResult> MarkInProgress(int id)
        {
            var complaint = await _context.Complaints.FindAsync(id);

            if (complaint == null)
                return NotFound();

            complaint.Status = ComplaintStatus.InProgress;

            complaint.UpdatedDate = DateTime.Now;

            _context.ComplaintHistories.Add(
                new ComplaintHistory
                {
                    ComplaintId = complaint.Id,
                    Action = "Marked In Progress",
                    PerformedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now
                });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Complaints));
        }
        [HttpPost]
        public async Task<IActionResult> Assign(int id,string adminId)
        {
            var complaint = await _context.Complaints.FindAsync(id);

            if (complaint == null)
                return NotFound();

            complaint.AssignedAdminId = adminId;

            complaint.Status = ComplaintStatus.InProgress;

            complaint.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Complaints));
        }
    }
}