// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;
using BookListApp.Models;
using System.Collections.Generic;

namespace BookListApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var books = new List<Book>
            {
                new Book { Id = 1, Title = "To Kill a Mockingbird", Author = "Harper Lee" },
                new Book { Id = 2, Title = "1984", Author = "George Orwell" },
                new Book { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" }
            };

            // Pass the list to the view
            return View(books);
        }

        // other default actions (Privacy, Error) can remain unchanged
    }
}
