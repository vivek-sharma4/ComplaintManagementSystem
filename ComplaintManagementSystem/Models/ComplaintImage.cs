using System.ComponentModel.DataAnnotations.Schema;

namespace ComplaintManagementSystem.Models
{
    public class ComplaintImage
    {
        public int Id { get; set; }

        public string ImagePath { get; set; }

        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public Complaint Complaint { get; set; }
    }
}