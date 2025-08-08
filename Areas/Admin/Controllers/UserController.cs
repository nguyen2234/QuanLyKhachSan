using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Areas.Admin.Models;
using ks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly DataContext _context;
        public UserController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var mnList = _context.users.ToList();
            return View(mnList);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.users.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            return View(mn);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delus = _context.users.Find(id);
            if (delus == null)
            {
                return NotFound();
            }
            _context.users.Remove(delus);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}