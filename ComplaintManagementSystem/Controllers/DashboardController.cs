using ComplaintManagementSystem.Data;
using ComplaintManagementSystem.Models;
using ComplaintManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplaintManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardViewModel model =
                new DashboardViewModel
                {
                    TotalComplaints = _context.Complaints.Count(),

                    OpenComplaints = _context.Complaints.Count(x => x.Status == ComplaintStatus.Open),

                    InProgressComplaints = _context.Complaints.Count(x => x.Status == ComplaintStatus.InProgress),

                    ResolvedComplaints = _context.Complaints.Count(x => x.Status == ComplaintStatus.Resolved),

                    ClosedComplaints = _context.Complaints.Count(x => x.Status == ComplaintStatus.Closed),

                    HighPriorityComplaints =_context.Complaints.Count(x => x.Priority == PriorityLevel.High),

                    CriticalComplaints = _context.Complaints.Count(x => x.Priority == PriorityLevel.Critical)
                };

            return View(model);
        }
    }
}