namespace ComplaintManagementSystem.Models
{
    public class ComplaintHistory
    {
        public int Id { get; set; }

        public int ComplaintId { get; set; }

        public string Action { get; set; }

        public string PerformedBy { get; set; }

        public DateTime CreatedDate
        { get; set; }
    }
}
