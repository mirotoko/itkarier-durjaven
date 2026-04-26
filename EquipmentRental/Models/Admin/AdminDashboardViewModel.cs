namespace EquipmentRental.Models
{
    /// <summary>
    /// Carries summary statistics shown on the admin home page (3.8).
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalEquipment { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
    }
}