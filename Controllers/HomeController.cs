using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ASPNETCore_DB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SQLiteDBContext _context;
        private readonly IDBInitializer _seedDatabase;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            SQLiteDBContext context,
            IDBInitializer seedDatabase,
            UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _context = context;
            _seedDatabase = seedDatabase;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var email = User.Identity.Name?.ToLower();
                ViewData["UserID"] = _userManager.GetUserId(User);
                ViewData["UserName"] = email;

                if (User.IsInRole("Admin"))
                {
                    ViewData["UserRole"] = "Admin";
                }
                else if (User.IsInRole("User"))
                {
                    var isStudent = _context.Students.Any(s => s.Email.ToLower() == email);
                    var isConsumer = _context.Consumers.Any(c => c.Email.ToLower() == email);

                    if (isStudent)
                        ViewData["UserRole"] = "Student";
                    else if (isConsumer)
                        ViewData["UserRole"] = "Consumer";
                    else
                        ViewData["UserRole"] = "User"; // Registered but has not filled profile
                }
            }

            return View();
        }

        public IActionResult SeedDatabase()
        {
            _seedDatabase.Initialize(_context);
            ViewBag.SeedDbFeedback = "Database created and seeded.";
            return View("SeedDatabase");
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
