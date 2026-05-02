using Microsoft.AspNetCore.Mvc;
using EnquiryProcess.Models.ViewModels;
using EnquiryProcess.Services.Interfaces;

namespace EnquiryProcess.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _service;

        public AccountController(IUserService service)
        {
            _service = service;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = _service.Login(model.UserName, model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserName", user.UserName ?? "");
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid Username or Password");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}