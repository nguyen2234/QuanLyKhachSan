using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using ks.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ks.Controllers
{
    public class BookController : Controller
    {
        private readonly ILogger<BookController> _logger;
        private readonly DataContext _context;
        public BookController(ILogger<BookController> logger, DataContext context)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(Book book)
        {
            if (!ModelState.IsValid || book.StartDateTime < DateTime.Now)
            {
                return RedirectToAction("Index");

            }
            book.userid = Functions._userid;
            int bookid = 0;
            try
            {
                bookid = _context.books.OrderByDescending(p => p.BookId)
                  .Select(p => p.BookId)
                  .FirstOrDefault();
            }
            catch
            {
                bookid = 0;
            }
            book.BookId = bookid + 1;

            _context.books.Add(book);
            _context.SaveChanges();
            return RedirectToAction("Index", "DichVu");
        }
        public IActionResult History()
        {
            var hismn = _context.books.Where(m => m.userid == Functions._userid).ToList();
            return View(hismn);

        }

    }
}