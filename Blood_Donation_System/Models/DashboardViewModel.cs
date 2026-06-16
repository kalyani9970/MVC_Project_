namespace Blood_Donation_System.Models
{
    public class DashboardViewModel
    {
        public int TotalDonors { get; set; }
        public int AvailableDonors { get; set; }
        public int PendingRequests { get; set; }
        public int TotalRequests { get; set; }
        public List<BloodInventory> Inventory { get; set; } = new();
        public List<BloodRequest> RecentRequests { get; set; } = new();
    }
}
