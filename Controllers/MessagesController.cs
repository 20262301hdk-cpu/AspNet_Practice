using Microsoft.AspNetCore.Mvc;

namespace AspNet_Practice.Controllers
{
    public class MessagesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
