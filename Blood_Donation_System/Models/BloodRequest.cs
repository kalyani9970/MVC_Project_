using System.ComponentModel.DataAnnotations;

namespace Blood_Donation_System.Models
{
    public enum RequestStatus
    {
        Pending, Approved, Fulfilled, Rejected
    }
    public class BloodRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Blood type is required")]
        [Display(Name = "Blood Type")]
        public string BloodType { get; set; } = string.Empty;

        [Required]
        [Range(1, 20, ErrorMessage = "Units must be between 1 and 20")]
        [Display(Name = "Units Required")]
        public int UnitsRequired { get; set; }

        [Required]
        [Display(Name = "Hospital Name")]
        public string HospitalName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Display(Name = "Request Date")]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Display(Name = "Status")]
        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }
}
