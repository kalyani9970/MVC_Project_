using Blood_Donation_System.Data;
using Blood_Donation_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Blood_Donation_System.Controllers
{
    public class DonorController : Controller
    {
        private readonly AppDbContext _context;
        public DonorController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(string? searchBloodType, string? searchCity)
        {
            var donors = _context.Donors.AsQueryable();
            if (!string.IsNullOrEmpty(searchBloodType))
                donors = donors.Where(d => d.BloodType == searchBloodType);
            if (!string.IsNullOrEmpty(searchCity))
                donors = donors.Where(d => d.City.Contains(searchCity));
            ViewBag.SearchBloodType = searchBloodType;
            ViewBag.SearchCity = searchCity;
            ViewBag.BloodTypes = GetBloodTypes();
            return View(donors.OrderByDescending(d => d.RegistrationDate).ToList());
        }
        public IActionResult Details(int id)
        {
            var donor = _context.Donors.FirstOrDefault(d => d.Id == id);
            if (donor == null) 
                return NotFound();
            return View(donor);
        }
        public IActionResult Create()
        {
            ViewBag.BloodTypes = GetBloodTypes();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Donor donor)
        {
            if (ModelState.IsValid)
            {
                donor.RegistrationDate = DateTime.Now;
                _context.Donors.Add(donor);
                _context.SaveChanges();
                TempData["Success"] = $"Donor '{donor.FullName}' registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.BloodTypes = GetBloodTypes();
            return View(donor);
        }
        public IActionResult Edit(int id)
        {
            var donor = _context.Donors.FirstOrDefault(d => d.Id == id);
            if (donor == null) return NotFound();
            ViewBag.BloodTypes = GetBloodTypes();
            return View(donor);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Donor donor)
        {
            if (id != donor.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = _context.Donors.FirstOrDefault(d => d.Id == id);
                if (existing == null) 
                    return NotFound();
                existing.FullName = donor.FullName;
                existing.Age = donor.Age;
                existing.BloodType = donor.BloodType;
                existing.ContactNumber = donor.ContactNumber;
                existing.Email = donor.Email;
                existing.City = donor.City;
                existing.LastDonationDate = donor.LastDonationDate;
                existing.IsAvailable = donor.IsAvailable;
                _context.SaveChanges();
                TempData["Success"] = "Donor updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.BloodTypes = GetBloodTypes();
            return View(donor);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var donor = _context.Donors.FirstOrDefault(d => d.Id == id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                _context.SaveChanges();
                TempData["Success"] = "Donor removed successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
        private static List<string> GetBloodTypes() => new() { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
    }
}
