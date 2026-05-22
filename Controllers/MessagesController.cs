using Microsoft.AspNetCore.Mvc;

namespace AspNet_Practice.Controllers
{
    public class MessagesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "図書管理システムへようこそ";
            return View();
        }
    }
}
