using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyanTextReject.Models;

namespace MyanTextReject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitForm(FormData model)
        {
            if (ModelState.IsValid)
            {
                // If the data is valid, you can process it here.
                // For example, save to a database.
                // ...

                // Redirect to a success page or view.
                return View("Success");
            }

            // If ModelState is not valid, it means validation failed.
            // The framework automatically adds the error message to ModelState.
            // We return the same view so the user can see the errors.
            return View("Index", model);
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
