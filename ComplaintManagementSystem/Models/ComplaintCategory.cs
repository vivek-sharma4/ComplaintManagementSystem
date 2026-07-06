using System.ComponentModel.DataAnnotations;

namespace ComplaintManagementSystem.Models
{
    public class ComplaintCategory
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<Complaint>? Complaints { get; set; }
    }
}