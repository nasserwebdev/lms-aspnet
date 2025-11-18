using System.Diagnostics;
using LMS_AspNet.Data;
using LMS_AspNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMS_AspNet.Controllers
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

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Courses()
        {
            return View();
        }

        public IActionResult Team()
        {
            return View();
        }

        public IActionResult Testimonials()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public async Task<IActionResult> SendMessage(ContactForm c1)
        {
            if(ModelState.IsValid)
            {
                await _context.ContactForm.AddAsync(c1);
                await _context.SaveChangesAsync();
                // Use Temp Data to send a success message
                TempData["SuccessMessage"] = "Thank You! We received your message successfully.";
                return RedirectToAction("Contact");
            } else
            {
                TempData["WarningMessage"] = "Please check your data again";
                return View("Contact", c1);
            }
        }

        public IActionResult Join()
        {
            return View();
        }

        public IActionResult Instructor()
        {
            return View();
        }

        public IActionResult Student()
        {
            return View();
        }

        public async Task<IActionResult> Signup(NewsLetter n1)
        {
            if(ModelState.IsValid)
            {
                await _context.NewsLetter.AddAsync(n1);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thank you for subscribe in our newsletter.";
                return View("Index");
            } else
            {
                TempData["WarningMessage"] = "Please check email format";
                return View("Index", n1);
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
