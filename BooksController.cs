using Microsoft.AspNetCore.Mvc;
using Tapshiriq_7.Models;
using System.Linq;

namespace Tapshiriq_7.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Xosrov və Şirin", Author = "Nizami Gəncəvi", ISBN = "111222", Price = 15 },
            new Book { Id = 2, Title = "Səfillər", Author = "Viktor Hüqo", ISBN = "333444", Price = 20 }
        };

        public IActionResult Edit(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book updatedBook)
        {
            var existingBook = _books.FirstOrDefault(b => b.Id == updatedBook.Id);
            if (existingBook != null)
            {
                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.ISBN = updatedBook.ISBN;
                existingBook.Price = updatedBook.Price;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteByISBN(string isbn)
        {
            var book = _books.FirstOrDefault(b => b.ISBN == isbn);
            if (book != null)
            {
                _books.Remove(book);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Index() => View(_books);
    }
}