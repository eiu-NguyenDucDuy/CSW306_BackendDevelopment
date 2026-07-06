using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    public class ChatViewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Group()
        {
            return View();
        }

        public IActionResult Private()
        {
            return View();
        }
    }
}