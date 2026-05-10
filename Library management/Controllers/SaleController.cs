using BLL.Services;
using Library_management.AuthFilters;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Logged]
    public class SaleController : Controller
    {
        public IActionResult Buy(int bookId)
        {
            var userId = HttpContext.Session.GetInt32("userId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            SaleService.Buy(userId.Value, bookId);

            return RedirectToAction("Index", "Book");
        }

        [AdminAccess]
        public IActionResult Index()
        {
            var data = SaleService.Get();
            return View(data);
        }
    }
}