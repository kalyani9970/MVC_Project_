using Blood_Donation_System.Data;
using Microsoft.AspNetCore.Mvc;

namespace Blood_Donation_System.Controllers
{
    public class InventoryController : Controller
    {
        private readonly AppDbContext _context;
        public InventoryController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var inventory = _context.BloodInventories.OrderBy(i => i.BloodType).ToList();
            return View(inventory);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateUnits(int id, int units)
        {
            var item = _context.BloodInventories.FirstOrDefault(i => i.Id == id);
            if (item == null) 
                return NotFound();
            if (units < 0)
            {
                TempData["Error"] = "Units cannot be negative.";
                return RedirectToAction(nameof(Index));
            }
            item.AvailableUnits = units;
            item.LastUpdated = DateTime.Now;
            _context.SaveChanges();
            TempData["Success"] = $"{item.BloodType} inventory updated to {units} units.";
            return RedirectToAction(nameof(Index));
        }
    }
}
