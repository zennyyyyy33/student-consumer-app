using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCore_DB.Controllers
{
    public class PagesController : Controller
    {
        // GET: /Pages/About
        public IActionResult About()
        {
            return View();
        }

        // GET: /Pages/Contact
        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        // POST: /Pages/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Here you can implement actual email logic.
                TempData["Message"] = "Thanks for your message! We'll get back to you soon.";
                return RedirectToAction("Contact");
            }

            return View(model);
        }
        public IActionResult PromoDetails(int id)
        {
            // You can later connect this to a Promotion model if needed
            return View();
        }

    }
}
