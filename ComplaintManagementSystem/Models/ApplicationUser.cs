using Microsoft.AspNetCore.Identity;

namespace ComplaintManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Complaint>? Complaints { get; set; }
    }
}