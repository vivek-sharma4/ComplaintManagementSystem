using ComplaintManagementSystem.Data;
using ComplaintManagementSystem.Models;
using ComplaintManagementSystem.Services;
using ComplaintManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ComplaintManagementSystem.Controllers
{
    [Authorize]
    public class ComplaintController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly FileUploadService _fileService;
        private readonly EmailService _emailService;

        public ComplaintController(ApplicationDbContext context, FileUploadService fileService, EmailService emailService)
        {
            _context = context;
            _fileService = fileService;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool isAdmin = User.IsInRole("Admin");

            var complaints = isAdmin
                ? await _context.Complaints
                    .Include(x => x.Category)
                    .Include(x => x.User)
                    .ToListAsync()

                : await _context.Complaints
                    .Where(x => x.UserId == userId)
                    .Include(x => x.Category)
                    .ToListAsync();

            return View(complaints);
        }

       
        [HttpGet]
        public IActionResult Create()
        {
            var model = new ComplaintCreateViewModel
            {
                Categories = _context.ComplaintCategories
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComplaintCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories =
                    _context.ComplaintCategories
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    })
                    .ToList();

                return View(model);
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var complaint = new Complaint
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                CategoryId = model.CategoryId,
                UserId = userId,
                Status = ComplaintStatus.Open
            };

            _context.Complaints.Add(complaint);

            await _context.SaveChangesAsync();

            var currentUser =
                await _context.Users
                    .FirstOrDefaultAsync(x => x.Id == userId);

            if (currentUser != null)
            {
                await _emailService.SendEmailAsync(
                    currentUser.Email,
                    "Complaint Submitted Successfully",
                    $@"
                    <h2>Complaint Submitted</h2>

                    <p>
                        Your complaint has been registered successfully.
                    </p>

                    <b>Title:</b> {complaint.Title}
                    <br/>

                    <b>Status:</b> Open
                    <br/><br/>

                    Thank you for using Complaint Management System.
                    ");
            }

            if (model.ImageFile != null)
            {
                var imagePath =
                    await _fileService.UploadFileAsync(
                        model.ImageFile);

                var image = new ComplaintImage
                {
                    ComplaintId = complaint.Id,
                    ImagePath = imagePath
                };

                _context.ComplaintImages.Add(image);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var complaint = await _context.Complaints.Include(x => x.Category)
                    .Include(x => x.Images)
                    .Include(x => x.Comments)
                    .ThenInclude(c => c.User)
                    .FirstOrDefaultAsync(x => x.Id == id);

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }
        public async Task<IActionResult>Search(string keyword)
        {
            var complaints =
                await _context.Complaints
                    .Where(x =>
                        x.Title.Contains(keyword)
                        ||
                        x.Description.Contains(keyword))
                    .ToListAsync();

            return View(
                "Index",
                complaints);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int complaintId, string commentText)
        {
            string userId =User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment =
                new ComplaintComment
                {
                    ComplaintId = complaintId,
                    UserId = userId,
                    CommentText = commentText
                };

            _context.ComplaintComments.Add(comment);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details),new { id = complaintId });
        }

    }
}