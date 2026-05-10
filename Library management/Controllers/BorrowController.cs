using BLL.DTOs;
using BLL.Services;
using Library_management.AuthFilters;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Logged]
    public class BorrowController : Controller
    {
        public IActionResult Create(int bookId)
        {
            var userId = HttpContext.Session.GetInt32("userId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var borrowDate = DateTime.Now;

            var data = new BorrowDTO
            {
                BookId = bookId,
                UserId = userId.Value,
                BorrowDate = borrowDate,
                ReturnDate = borrowDate.AddDays(5),
                Status = "Borrowed"
            };
            BorrowService.Create(data);

            return RedirectToAction("Index", "Book");
        }

        [AdminAccess]
        public IActionResult History()
        {
            var data = BorrowService.Get();
            return View(data);
        }

        [AdminAccess]
        public IActionResult ReturnBook(int id)
        {
            BorrowService.ReturnBook(id);

            return RedirectToAction("History");
        }
    }
}