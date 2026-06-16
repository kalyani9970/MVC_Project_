using Blood_Donation_System.Data;
using Blood_Donation_System.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Blood_Donation_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var vm = new DashboardViewModel
            {
                TotalDonors = _context.Donors.Count(),
                AvailableDonors = _context.Donors.Count(d => d.IsAvailable),
                TotalRequests = _context.BloodRequests.Count(),
                PendingRequests = _context.BloodRequests.Count(r => r.Status == RequestStatus.Pending),
                Inventory = _context.BloodInventories.ToList(),
                RecentRequests = _context.BloodRequests.OrderByDescending(r => r.RequestDate).Take(5).ToList()
            };
            return View(vm);
        }
    }
}
