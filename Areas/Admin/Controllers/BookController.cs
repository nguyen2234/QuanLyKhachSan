using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")] 
    public class BookController : Controller
    {
        private readonly DataContext _context; 
        public BookController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var book = _context.books.OrderBy(b => b.BookId).ToList();
            return View(book);
        }


        //delete
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.books.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            return View(mn);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delBk = _context.books.Find(id);
            if (delBk == null)
            {
                return NotFound();
            }
            _context.books.Remove(delBk);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        //Edit
        public IActionResult Edit(int? id) 
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.books.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            var mnList = (from m in _context.books
                          select new SelectListItem()
                          {
                              Text = m.Name,
                              Value = m.BookId.ToString(), 
                          }).ToList();
            mnList.Insert(0, new SelectListItem()
            {
                Text = "---Select---",
                Value = string.Empty
            });
            ViewBag.mnList = mnList;
            return View(mn);
        }
        [HttpPost] 
        public IActionResult Edit(Book mn)
        {
            if (ModelState.IsValid)
            {
                _context.books.Update(mn);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(mn);
        }
    }
}
