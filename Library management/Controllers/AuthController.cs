using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDTO data)
        {
            if (ModelState.IsValid)
            {
                if (AuthService.IsEmailExist(data.Email))
                {
                    ViewBag.Msg = "Email already registered";
                    return View(data);
                }

                AuthService.Register(data);

                return RedirectToAction("Login");
            }

            return View(data);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDTO data)
        {
            if (ModelState.IsValid)
            {
                var user = AuthService.Authenticate(data.Username, data.Password);
                if (user != null)
                {
                    HttpContext.Session.SetString("user", user.Email.Trim());
                    HttpContext.Session.SetString("role", user.Role.Trim());
                    HttpContext.Session.SetInt32("userId", user.Id);

                    Response.Cookies.Append("userEmail", user.Email.Trim());

                    return RedirectToAction("Index", "Book");
                }
            }

            ViewBag.Msg = "Invalid Email or Password";
            return View(data);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("userEmail");

            return RedirectToAction("Login");
        }
    }
}