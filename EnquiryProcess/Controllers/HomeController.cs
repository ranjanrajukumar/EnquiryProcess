using Microsoft.AspNetCore.Mvc;

namespace EnquiryProcess.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}