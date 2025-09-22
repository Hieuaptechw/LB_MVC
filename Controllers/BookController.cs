using Library.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Library.Controllers
{
    public class BookController : Controller
    {
        // Dữ liệu giả lập trong bộ nhớ
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Name = "C++ Programming", Author = "Bjarne Stroustrup", YearPublished = 1991, Quantity = 10, CategoryId = 1 },
            new Book { Id = 2, Name = "C# Programming", Author = "Anders Hejlsberg", YearPublished = 2001, Quantity = 5, CategoryId = 1 }
        };

        private static List<Category> _categories = new List<Category>
        {
            new Category { Id = 1, Name = "Programming" },
            new Category { Id = 2, Name = "Science" }
        };

        // GET: Book
        public IActionResult Index()
        {
            return View(_books);
        }

        // GET: Book/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = _categories;
            return View();
        }

        // POST: Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                book.Id = _books.Max(b => b.Id) + 1;  // Tạo ID mới cho sách
                _books.Add(book);
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = _categories;
            return View(book);
        }

        // GET: Book/Edit/{id}
        public IActionResult Edit(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            ViewData["Categories"] = _categories;
            return View(book);
        }

        // POST: Book/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            var existingBook = _books.FirstOrDefault(b => b.Id == id);
            if (existingBook != null)
            {
                existingBook.Name = book.Name;
                existingBook.Author = book.Author;
                existingBook.YearPublished = book.YearPublished;
                existingBook.Quantity = book.Quantity;
                existingBook.CategoryId = book.CategoryId;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Book/Delete/{id}
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: Book/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _books.Remove(book);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Book/Details/{id}
        public IActionResult Details(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: Book/Search
        public IActionResult Search(string searchQuery)
        {
            var books = _books.Where(b => b.Name.Contains(searchQuery) || b.Author.Contains(searchQuery)).ToList();
            return View("Index", books);
        }

        // POST: Book/Borrow
        [HttpPost]
        public IActionResult Borrow(int bookId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null || book.Quantity <= 0)
            {
                return BadRequest("Số lượng sách không đủ để mượn.");
            }

            book.Quantity--;  // Giảm số lượng sách khi mượn
            return RedirectToAction(nameof(Index));
        }
    }
}
