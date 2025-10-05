using Microsoft.AspNetCore.Mvc;

namespace DemoAssignment01.Properties.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
    }
}
