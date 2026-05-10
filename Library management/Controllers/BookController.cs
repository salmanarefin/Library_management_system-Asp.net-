using BLL.DTOs;
using BLL.Services;
using Library_management.AuthFilters;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Logged]
    public class BookController : Controller
    {
        public IActionResult Index(string search)
        {
            var data = BookService.Get();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    x.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Author.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Isbn.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            ViewBag.Search = search;

            return View(data);
        }
        [AdminAccess]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [AdminAccess]
        [HttpPost]
        public IActionResult Create(BookDTO dto)
        {
            if (ModelState.IsValid)
            {
                BookService.Create(dto);
                return RedirectToAction("Index");
            }

            return View(dto);
        }
        [AdminAccess]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = BookService.Get(id);
            return View(data);
        }
        [AdminAccess]
        [HttpPost]
        public IActionResult Edit(BookDTO dto)
        {
            if (ModelState.IsValid)
            {
                BookService.Update(dto);
                return RedirectToAction("Index");
            }

            return View(dto);
        }
        [AdminAccess]
        public IActionResult Delete(int id)
        {
            BookService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}