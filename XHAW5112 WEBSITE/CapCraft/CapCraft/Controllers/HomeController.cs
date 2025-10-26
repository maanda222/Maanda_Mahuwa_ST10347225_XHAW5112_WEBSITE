using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CapCraft.Models;


namespace CapCraft.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // 1. Corresponds to the Home/Index link
        public IActionResult Index()
        {
            return View();
        }

        // 2. Corresponds to the About Us link
        public IActionResult AboutUs()
        {
            ViewData["Title"] = "About Us"; // Sets the page title
            return View();
        }

        // 3. Corresponds to the Bookings link
        public IActionResult Bookings()
        {
            ViewData["Title"] = "Bookings";
            return View();
        }

        // 4. Corresponds to the Gallery link
        public IActionResult Gallery()
        {
            ViewData["Title"] = "Gallery";
            return View();
        }

        // 5. Corresponds to the Contact Us link
        public IActionResult ContactUs()
        {
            ViewData["Title"] = "Contact Us";
            return View();
        }

        // --- NEW POST ACTION FOR CONTACT FORM ---

        [HttpPost] // CRITICAL: This attribute tells MVC this method handles POST requests
        [ValidateAntiForgeryToken] // CRITICAL: This validates the security token from the form
        public IActionResult ProcessContact(string name, string email, string subject, string message)
        {
            // 1. **Data Validation:** Check if the submitted data is valid (omitted for brevity)
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                // If invalid, redirect back to the form with an error message
                TempData["Error"] = "Please fill out all required fields.";
                return RedirectToAction("ContactUs");
            }

            // 2. **Processing/Saving:** // In a real application, you would:
            // a) Send an email to yourself (e.g., using SmtpClient or a service like SendGrid)
            // b) Save the inquiry details to a database

            // Example logging (check this in the Visual Studio output window)
            _logger.LogInformation("New Contact Inquiry from {Email}. Subject: {Subject}", email, subject);

            // 3. **Success Response:** // Redirect the user to a confirmation page.
            TempData["Success"] = "Thank you for your inquiry, CapCraft will respond within 24 hours!";
            return RedirectToAction("ContactConfirmation"); // We need a new View for this!
        }


        // New Action to display the confirmation message
        public IActionResult ContactConfirmation()
        {
            ViewData["Title"] = "Submission Complete";
            return View();
        }

        // --- END NEW ACTIONS ---

        // Default Privacy and Error actions are typically left as-is
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    } // CLOSES the public class HomeController
} // CLOSES the namespace CapCraft.Controllers
