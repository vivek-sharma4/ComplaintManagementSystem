using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintManagementSystem.Models
{
    public class Complaint
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public PriorityLevel Priority { get; set; }

        public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public string? ResolutionComment { get; set; }

        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public ComplaintCategory Category { get; set; }
        public ICollection<ComplaintComment>? Comments { get; set; }

        public ICollection<ComplaintImage>? Images { get; set; }
        public ICollection<ComplaintHistory>? Histories { get; set; }
        public string? AssignedAdminId { get; set; }

        [ForeignKey(nameof(AssignedAdminId))]
        public ApplicationUser? AssignedAdmin { get; set; }
    }
}