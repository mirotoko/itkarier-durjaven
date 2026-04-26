using System.Diagnostics;
using EquipmentRental.Data.Enums;
using EquipmentRental.Data.Persistence;
using EquipmentRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var viewModel = new AdminDashboardViewModel
                {
                    TotalUsers = await _context.Users.CountAsync(),
                    TotalEquipment = await _context.Equipment.CountAsync(),
                    TotalRequests = await _context.Requests.CountAsync(),
                    PendingRequests = await _context.Requests
                        .CountAsync(r => r.Status == RequestStatus.OnHold)
                };

                return View("AdminDashboard", viewModel);
            }

            // Regular users see the default landing page
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}