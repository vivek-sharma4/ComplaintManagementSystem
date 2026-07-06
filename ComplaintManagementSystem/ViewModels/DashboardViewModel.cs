namespace ComplaintManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalComplaints { get; set; }

        public int OpenComplaints { get; set; }

        public int InProgressComplaints { get; set; }

        public int ResolvedComplaints { get; set; }

        public int ClosedComplaints { get; set; }
        public int HighPriorityComplaints { get; set; }

        public int CriticalComplaints { get; set; }
    }
}