using System.Diagnostics;
using AspNet_Practice.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspNet_Practice.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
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

        [HttpGet]
        public IActionResult ShowIndexDirectly()
        {
            return View("Index");
        }

        [HttpGet]
        public IActionResult RedirectToIndex()
        {
            return RedirectToAction(nameof(Index));
        }
    }
}
