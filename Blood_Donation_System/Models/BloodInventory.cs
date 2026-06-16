using System.ComponentModel.DataAnnotations;

namespace Blood_Donation_System.Models
{
    public class BloodInventory
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Blood Type")]
        public string BloodType { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000, ErrorMessage = "Units must be between 0 and 10000")]
        [Display(Name = "Available Units")]
        public int AvailableUnits { get; set; }

        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Computed property — no DB column needed
        public string StockStatus => AvailableUnits switch
        {
            0 => "Out of Stock",
            <= 10 => "Critical",
            <= 30 => "Low",
            _ => "Available"
        };

        public string StockBadgeColor => StockStatus switch
        {
            "Out of Stock" => "danger",
            "Critical" => "danger",
            "Low" => "warning",
            _ => "success"
        };
    }
}
