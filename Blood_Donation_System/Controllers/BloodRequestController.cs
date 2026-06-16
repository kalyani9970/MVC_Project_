using Blood_Donation_System.Data;
using Blood_Donation_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Blood_Donation_System.Controllers
{
    public class BloodRequestController : Controller
    {
        private readonly AppDbContext _context;
        public BloodRequestController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(string? status)
        {
            var requests = _context.BloodRequests.AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<RequestStatus>(status, out var parsedStatus))
                requests = requests.Where(r => r.Status == parsedStatus);
            ViewBag.StatusFilter = status;
            return View(requests.OrderByDescending(r => r.RequestDate).ToList());
        }
        public IActionResult Create()
        {
            ViewBag.BloodTypes = GetBloodTypes();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BloodRequest request)
        {
            if (ModelState.IsValid)
            {
                request.RequestDate = DateTime.Now;
                request.Status = RequestStatus.Pending;
                _context.BloodRequests.Add(request);
                _context.SaveChanges();
                TempData["Success"] = "Blood request submitted successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.BloodTypes = GetBloodTypes();
            return View(request);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var request = _context.BloodRequests.FirstOrDefault(r => r.Id == id);
            if (request == null) 
                return NotFound();
            if (Enum.TryParse<RequestStatus>(status, out var newStatus))
            {
                request.Status = newStatus;
                // If fulfilled, deduct from inventory
                if (newStatus == RequestStatus.Fulfilled)
                {
                    var inventory = _context.BloodInventories.FirstOrDefault(i => i.BloodType == request.BloodType);
                    if (inventory != null && inventory.AvailableUnits >= request.UnitsRequired)
                    {
                        inventory.AvailableUnits -= request.UnitsRequired;
                        inventory.LastUpdated = DateTime.Now;
                    }
                    else
                    {
                        TempData["Error"] = "Insufficient blood units in inventory!";
                        return RedirectToAction(nameof(Index));
                    }
                }
                _context.SaveChanges();
                TempData["Success"] = $"Request status updated to '{status}'.";
            }
            return RedirectToAction(nameof(Index));
        }
        private static List<string> GetBloodTypes() => new() { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
    }
}
