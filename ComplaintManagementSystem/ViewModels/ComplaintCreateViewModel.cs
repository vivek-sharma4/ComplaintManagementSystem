using ComplaintManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagementSystem.ViewModels
{
    using Microsoft.AspNetCore.Mvc.Rendering;

    public class ComplaintCreateViewModel
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public PriorityLevel Priority { get; set; }

        public int CategoryId { get; set; }

        public IFormFile? ImageFile { get; set; }
        public List<SelectListItem>? Categories { get; set; }
    }
}