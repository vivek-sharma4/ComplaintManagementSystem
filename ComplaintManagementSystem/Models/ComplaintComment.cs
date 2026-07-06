using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintManagementSystem.Models
{
    public class ComplaintComment
    {
        public int Id { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public Complaint Complaint { get; set; }

        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }
    }
}